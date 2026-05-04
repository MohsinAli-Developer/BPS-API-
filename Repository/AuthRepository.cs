using System.Diagnostics;

namespace BPS_API.Repository
{
    using BPS_API.Models;
    using Oracle.ManagedDataAccess.Client;
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _configuration;

        public AuthRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<LoginModel> LoginAsync(string empid, string password, string uniqueKey)
        {
            try
            {
                var connStr = _configuration.GetConnectionString("ChallanConnection");

                await using var conn = new OracleConnection(connStr);
                await conn.OpenAsync();

                // 1️⃣ Check Login Credentials
                await using var loginCmd = new OracleCommand(@"
        SELECT USER_NAME, USER_PASS 
        FROM LOGIN_INFO 
        WHERE USER_NAME = :emp_id 
        AND USER_PASS = :emp_pass", conn);

                loginCmd.Parameters.Add(new OracleParameter("emp_id", empid));
                loginCmd.Parameters.Add(new OracleParameter("emp_pass", password));

                await using var reader = await loginCmd.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return null; // Invalid credentials
                }

                // 2️⃣ Check Unique Key in Table 1
                await using var keyCmd1 = new OracleCommand(@"
        SELECT COUNT(*) 
        FROM APP_INSTALLATION_RECORDS 
        WHERE DEVICEID = :uniqueKey AND EMP_ID = :empid", conn);

                keyCmd1.Parameters.Add(new OracleParameter("uniqueKey", uniqueKey));
                keyCmd1.Parameters.Add(new OracleParameter("empid", empid));

                var count1 = Convert.ToInt32(await keyCmd1.ExecuteScalarAsync());

                // 3️⃣ Check Unique Key in Table 2
                await using var keyCmd2 = new OracleCommand(@"
        SELECT COUNT(*) 
        FROM MAC_ADD_DTL 
        WHERE MAC_ADDRESS = :uniqueKey AND EMP_ID = :empid", conn);

                keyCmd2.Parameters.Add(new OracleParameter("uniqueKey", uniqueKey));
                keyCmd2.Parameters.Add(new OracleParameter("empid", empid));

                var count2 = Convert.ToInt32(await keyCmd2.ExecuteScalarAsync());

                string empName = null;
                await using var nameCmd = new OracleCommand(@"
            SELECT ENAME 
            FROM SPERS.V_EMPS 
            WHERE EMP_ID = :emp_id", conn);

                nameCmd.Parameters.Add(new OracleParameter("emp_id", empid));

                await using var nameReader = await nameCmd.ExecuteReaderAsync();
                if (await nameReader.ReadAsync())
                {
                    empName = nameReader["ENAME"]?.ToString();
                }

                // ✅ Everything valid → Login success

                // 4️⃣ If key not found in both tables → reject login
                if (count1 == 0 || count2 == 0)
                {
                    return null; // Device not authorized
                }

                // ✅ Everything valid → Login success
                return new LoginModel
                {
                    emp_id = empid,
                    password = password,
                    name = empName
                };
            }
            catch(Exception ex)
            {
                return new LoginModel
                {
                    emp_id = empid,
                    password = password
                };
            }
        }

    }
}
