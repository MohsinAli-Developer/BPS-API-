using BPS_API.Models;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;

namespace BPS_API.Repository
{
    public class ChallanRepository : IChallanRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public ChallanRepository(IConfiguration configuration,
                                IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        public async Task<List<ChlNatureModel>> GetChallanNature()
        {
            var doctors = new List<ChlNatureModel>();
            int serial = 1;

            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            using var cmd = new OracleCommand(@"
                SELECT CHL_NATURE_ID, CHL_NATURE_NM,CHALLAN_ROLE_ID FROM CHL_NATURE 
                WHERE CHALLAN_ROLE_ID = 1", conn);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new ChlNatureModel
                {
                    chl_nature_id = Convert.ToInt32(reader["CHL_NATURE_ID"].ToString()),
                    chl_nature_name = reader["CHL_NATURE_NM"]?.ToString(),
                    chl_Role_id = Convert.ToInt32(reader["CHALLAN_ROLE_ID"].ToString())
                });
            }
            return doctors;
        }

        public async Task<List<ChlTypeModel>> GetChallanType(int typeid)
        {
            var chltypdata = new List<ChlTypeModel>();

            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            using var cmd = new OracleCommand(@"
                SELECT CHL_TYPE_ID, CHL_TYPE_NM, CHALLAN_ROLE_ID, CHL_NATURE_ID, CHL_AMT FROM CHL_TYPE WHERE CHL_NATURE_ID = :typeid", conn);
            cmd.Parameters.Add(new OracleParameter("typeid", typeid));

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                chltypdata.Add(new ChlTypeModel
                {
                    chl_type_id = Convert.ToInt32(reader["CHL_TYPE_ID"].ToString()),
                    chl_type_name = reader["CHL_TYPE_NM"]?.ToString(),
                    chl_Role_id = Convert.ToInt32(reader["CHALLAN_ROLE_ID"].ToString()),
                    chl_nat_id = Convert.ToInt32(reader["CHL_NATURE_ID"].ToString()),
                    chl_amount = Convert.ToInt32(reader["CHL_AMT"].ToString()),


                });
            }
            return chltypdata;
        }

        public async Task<List<ChlPersonModel>> GetChallanPerson()
        {
            var chltypdata = new List<ChlPersonModel>();

            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            using var cmd = new OracleCommand(@"
                SELECT CP_TYPE_ID, CP_TYPE_NM FROM CHALLAN_PERSON_TYPE ", conn);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                chltypdata.Add(new ChlPersonModel
                {
                    chl_person_id = Convert.ToInt32(reader["CP_TYPE_ID"].ToString()),
                    chl_person_type = reader["CP_TYPE_NM"]?.ToString(),

                });
            }
            return chltypdata;
        }

        public async Task<List<ChlPrecinctModel>> GetChallanPrecinct()
        {
            var chltypdata = new List<ChlPrecinctModel>();

            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            using var cmd = new OracleCommand(@"
                SELECT PRECENT_ID, PRECENT_NM FROM PRECENT_MST ORDER BY PRECENT_ID
 ", conn);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                chltypdata.Add(new ChlPrecinctModel
                {
                    chl_precinct_id = Convert.ToInt32(reader["PRECENT_ID"].ToString()),
                    chl_precinct_nm = reader["PRECENT_NM"]?.ToString(),

                });
            }
            return chltypdata;
        }

        public async Task<List<ChlBlockModel>> GetChallanBlock(int percent_id)
        {
            var chltypdata = new List<ChlBlockModel>();

            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            using var cmd = new OracleCommand(@"
                SELECT BLOCK_ID, BLOCK_NM FROM BLOCK_MST WHERE PRECENT_ID = :percent_id OR PRECENT_ID IS NULL AND IS_ACTIVE = 'Y' ORDER BY BLOCK_ID
 ", conn);
            cmd.Parameters.Add(new OracleParameter("percent_id", percent_id));

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                chltypdata.Add(new ChlBlockModel
                {
                    chl_block_id = Convert.ToInt32(reader["BLOCK_ID"].ToString()),
                    chl_block_nm = reader["BLOCK_NM"]?.ToString(),

                });
            }
            return chltypdata;
        }

        public async Task<int> InsertChallan(ChlAddModel model)
        {
            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            await conn.OpenAsync();

            // 1️⃣ Get next MANUAL_BOOK
            string nextManualBook;
            using (var cmd = new OracleCommand(@"
            SELECT NVL(MAX(TO_NUMBER(SUBSTR(MANUAL_BOOK,5))),0) + 1
            FROM CHALLAN_MST
            WHERE SUBSTR(MANUAL_BOOK,1,4) = 'AND-'", conn))
            {
                var result = await cmd.ExecuteScalarAsync();
                nextManualBook = "AND-" + result.ToString().PadLeft(7, '0'); // e.g. AND-0000001
            }

            // 2️⃣ Get next CHALLAN_NO
            string nextChallanNo;
            using (var cmd = new OracleCommand(@"
            SELECT NVL(MAX(TO_NUMBER(SUBSTR(CHALLAN_NO,5))),0) + 1
            FROM CHALLAN_MST
            WHERE SUBSTR(CHALLAN_NO,1,4) = 'BCH-'", conn))
            {
                var result = await cmd.ExecuteScalarAsync();
                nextChallanNo = "BCH-" + result.ToString().PadLeft(5, '0'); // e.g. BCH-00001
            }

            string savedFilePath = null;
            if (!string.IsNullOrEmpty(model.FILE_PATH) && model.FILE_PATH != "string" && IsValidBase64OrImagePath(model.FILE_PATH))
            {
                try
                {
                    string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "ChallanImages");
                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    string fileExtension = GetImageExtension(model.FILE_PATH);
                    string fileName = $"{nextChallanNo}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                    string fullPath = Path.Combine(imagesFolder, fileName);

                    if (IsBase64String(model.FILE_PATH))
                    {
                        byte[] imageBytes;

                        if (model.FILE_PATH.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                        {
                            var base64Data = model.FILE_PATH.Substring(model.FILE_PATH.IndexOf(",") + 1);
                            imageBytes = Convert.FromBase64String(base64Data);
                        }
                        else
                        {
                            imageBytes = Convert.FromBase64String(model.FILE_PATH);
                        }

                        await System.IO.File.WriteAllBytesAsync(fullPath, imageBytes);
                        savedFilePath = Path.Combine("ChallanImages", fileName);
                    }
                    else if (System.IO.File.Exists(model.FILE_PATH))
                    {
                        // If FILE_PATH is a physical file path, copy the file
                        System.IO.File.Copy(model.FILE_PATH, fullPath, true);
                        savedFilePath = Path.Combine("ChallanImages", fileName);
                    }
                    // If it's not valid image data, don't save anything and leave file_path as null
                }
                catch (FormatException ex)
                {
                    // Log the error but don't throw - just don't save the image
                    // You might want to log this using your logging mechanism
                    Console.WriteLine($"Invalid image format: {ex.Message}");
                    savedFilePath = null;
                }
                catch (Exception ex)
                {
                    // Log other errors but don't throw - just don't save the image
                    Console.WriteLine($"Failed to save image: {ex.Message}");
                    savedFilePath = null;
                }
            }

            // 4️⃣ Insert record using calculated values
            using var cmdInsert = new OracleCommand(@"
            INSERT INTO CHALLAN_MST (
                CHL_NATURE_ID, CHL_TYPE_ID, CHALLAN_NO, HOUSE_NO, PRECINCT_ID, BLOCK_ID, PERSON,
                REF_BTK_NO, EVENT_DT, EVENT_TIME, CREATED_ON, CREATED_BY, IS_ACK, ACK_BY, ACK_ON,
                CHALLAN_PR_ID, CHALLANAMT, REMARKS, CHALLAN_ROLE_ID, PERSON_ADD, LOCATION, FILE_PATH,
                CP_TYPE_ID, IS_MAINT_BILL, MANUAL_BOOK, ACTUAL_AMOUNT, IS_ANDROID,
                IS_DISCONNECT, APP_VERSION, CHL_COUNT, CHALLAN_CATEGORY,
                CHALLAN_CALCULATED_AMT, CHALLAN_CATEGORY_ID, REG_NUMBER
            ) VALUES (
                :chl_nature_id, :chl_type_id, :challan_no, :house_no, :precinct_id, :block_id, :person,
                :ref_btk_no, :event_dt, :event_time, :created_on, :created_by, :is_ack, :ack_by, :ack_on,
                :challan_pr_id, :challanamt, :remarks, :challan_role_id, :person_add, :location, :file_path,
                :cp_type_id, :is_maint_bill, :manual_book, :actual_amount, :is_android,
                :is_disconnect, :app_version, :chl_count, :challan_category,
                :challan_calculated_amt, :challan_category_id, :reg_number
            )", conn);

            model.MANUAL_BOOK = nextManualBook;

            cmdInsert.BindByName = true;

            cmdInsert.Parameters.Add("chl_nature_id", OracleDbType.Int32).Value = model.CHL_NATURE_ID;
            cmdInsert.Parameters.Add("chl_type_id", OracleDbType.Int32).Value = model.CHL_TYPE_ID;
            cmdInsert.Parameters.Add("challan_no", OracleDbType.Varchar2).Value = nextChallanNo;
            cmdInsert.Parameters.Add("house_no", OracleDbType.Varchar2).Value = model.HOUSE_NO;
            cmdInsert.Parameters.Add("precinct_id", OracleDbType.Int32).Value = model.PRECINCT_ID;
            cmdInsert.Parameters.Add("block_id", OracleDbType.Int32).Value = model.BLOCK_ID;
            cmdInsert.Parameters.Add("person", OracleDbType.Varchar2).Value = model.PERSON;
            cmdInsert.Parameters.Add("ref_btk_no", OracleDbType.Varchar2).Value = model.REF_BTK_NO ?? (object)DBNull.Value;
            cmdInsert.Parameters.Add("event_dt", OracleDbType.Date).Value = model.EVENT_DT;
            cmdInsert.Parameters.Add("event_time", OracleDbType.Varchar2).Value = model.EVENT_TIME;
            cmdInsert.Parameters.Add("created_on", OracleDbType.Date).Value = model.CREATED_ON;
            cmdInsert.Parameters.Add("created_by", OracleDbType.Int32).Value = model.CREATED_BY;
            cmdInsert.Parameters.Add("is_ack", OracleDbType.Char).Value = model.IS_ACK;
            cmdInsert.Parameters.Add("ack_by", OracleDbType.Int32).Value = model.ACK_BY;
            cmdInsert.Parameters.Add("ack_on", OracleDbType.Date).Value = model.ACK_ON;
            cmdInsert.Parameters.Add("challan_pr_id", OracleDbType.Varchar2).Value = model.CHALLAN_PR_ID;
            cmdInsert.Parameters.Add("challanamt", OracleDbType.Int32).Value = model.CHALLANAMT;
            cmdInsert.Parameters.Add("remarks", OracleDbType.Varchar2).Value = model.REMARKS ?? (object)DBNull.Value;
            cmdInsert.Parameters.Add("challan_role_id", OracleDbType.Int32).Value = model.CHALLAN_ROLE_ID;
            cmdInsert.Parameters.Add("person_add", OracleDbType.Varchar2).Value = model.PERSON_ADD;
            cmdInsert.Parameters.Add("location", OracleDbType.Varchar2).Value = model.LOCATION;
            cmdInsert.Parameters.Add("file_path", OracleDbType.Varchar2).Value = savedFilePath ?? (object)DBNull.Value;
            cmdInsert.Parameters.Add("cp_type_id", OracleDbType.Int32).Value = model.CP_TYPE_ID;
            cmdInsert.Parameters.Add("is_maint_bill", OracleDbType.Char).Value = model.IS_MAINT_BILL;
            cmdInsert.Parameters.Add("manual_book", OracleDbType.Varchar2).Value = nextManualBook;
            cmdInsert.Parameters.Add("actual_amount", OracleDbType.Int32).Value = model.ACTUAL_AMOUNT;
            cmdInsert.Parameters.Add("is_android", OracleDbType.Char).Value = model.IS_ANDROID;
            cmdInsert.Parameters.Add("is_disconnect", OracleDbType.Char).Value = model.IS_DISCONNECT;
            cmdInsert.Parameters.Add("app_version", OracleDbType.Varchar2).Value = model.APP_VERSION;
            cmdInsert.Parameters.Add("chl_count", OracleDbType.Int32).Value = model.CHL_COUNT;
            cmdInsert.Parameters.Add("challan_category", OracleDbType.Varchar2).Value = model.CHALLAN_CATEGORY;
            cmdInsert.Parameters.Add("challan_calculated_amt", OracleDbType.Int32).Value = model.CHALLAN_CALCULATED_AMT;
            cmdInsert.Parameters.Add("challan_category_id", OracleDbType.Int32).Value = model.CHALLAN_CATEGORY_ID;
            cmdInsert.Parameters.Add("reg_number", OracleDbType.Varchar2).Value = model.REG_NUMBER;

            return await cmdInsert.ExecuteNonQueryAsync();
        }

        private bool IsBase64String(string base64)
        {
            if (string.IsNullOrEmpty(base64) || base64.Length % 4 != 0)
                return false;

            // Check for data URL pattern
            if (base64.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
            {
                var commaIndex = base64.IndexOf(",");
                if (commaIndex > 0 && commaIndex < base64.Length - 1)
                {
                    base64 = base64.Substring(commaIndex + 1);
                }
            }

            // Check if it contains only valid Base64 characters
            foreach (char c in base64)
            {
                if (!char.IsLetterOrDigit(c) && c != '+' && c != '/' && c != '=')
                    return false;
            }

            try
            {
                // Try to convert to test if it's valid
                Convert.FromBase64String(base64);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private bool IsValidBase64OrImagePath(string input)
        {
            if (string.IsNullOrEmpty(input))
                return false;

            // Check if it's a valid file path
            try
            {
                if (System.IO.File.Exists(input))
                    return true;
            }
            catch
            {
                // Ignore file path exceptions
            }

            // Check if it's a valid Base64 string
            return IsBase64String(input);
        }

        private string GetImageExtension(string imageData)
        {
            if (string.IsNullOrEmpty(imageData))
                return ".jpg";

            // Try to extract extension from data URL
            if (imageData.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
            {
                var match = System.Text.RegularExpressions.Regex.Match(imageData, @"data:image/(?<ext>[a-zA-Z0-9]+);");
                if (match.Success)
                {
                    return "." + match.Groups["ext"].Value;
                }
            }

            // Check if it's a file path
            if (System.IO.File.Exists(imageData))
            {
                return Path.GetExtension(imageData);
            }

            // Default extension
            return ".jpg";
        }

        public async Task<List<ChlAddModel>> GetTodayChallan(int empid)
        {
            try
            {
                var challanList = new List<ChlAddModel>();

                var connStr = _configuration.GetConnectionString("ChallanConnection");

                using var conn = new OracleConnection(connStr);
                using var cmd = new OracleCommand(@"
                SELECT c.* , cn.CHL_NATURE_NM, ct.CHL_TYPE_NM, cp.CP_TYPE_NM, p.PRECENT_NM, b.BLOCK_NM
                FROM CHALLAN_MST c 
                INNER JOIN CHL_TYPE ct
                ON c.CHL_TYPE_ID = ct.CHL_TYPE_ID

                INNER JOIN CHL_NATURE cn
                ON c.CHL_NATURE_ID = cn.CHL_NATURE_ID

                INNER JOIN CHALLAN_PERSON_TYPE cp
                ON c.CP_TYPE_ID = cP.CP_TYPE_ID

                INNER JOIN PRECENT_MST p
                ON p.PRECENT_ID = c.PRECINCT_ID

                INNER JOIN BLOCK_MST b
                ON c.BLOCK_ID = b.BLOCK_ID

                WHERE c.CREATED_BY = :empid 
                    AND TRUNC(c.CREATED_ON) = TRUNC(:todayDate)", conn);

                cmd.Parameters.Add("empid", OracleDbType.Int32).Value = empid;
                cmd.Parameters.Add("todayDate", OracleDbType.Date).Value = DateTime.Today;


                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    challanList.Add(new ChlAddModel
                    {
                        CHL_NATURE_ID = Convert.ToInt32(reader["CHL_NATURE_ID"]),
                        CHL_TYPE_ID = Convert.ToInt32(reader["CHL_TYPE_ID"]),
                        CHL_TYPE_NM = reader["CHL_TYPE_NM"]?.ToString() ?? string.Empty,
                        CP_TYPE_NM = reader["CP_TYPE_NM"]?.ToString() ?? string.Empty,
                        PRECENT_NM = reader["PRECENT_NM"]?.ToString() ?? string.Empty,
                        BLOCK_NM = reader["BLOCK_NM"]?.ToString() ?? string.Empty,
                        CHL_NATURE_NM = reader["CHL_NATURE_NM"]?.ToString() ?? string.Empty,

                        CHALLAN_NO = reader["CHALLAN_NO"]?.ToString(),
                        HOUSE_NO = reader["HOUSE_NO"]?.ToString(),
                        PRECINCT_ID = Convert.ToInt32(reader["PRECINCT_ID"]),
                        BLOCK_ID = Convert.ToInt32(reader["BLOCK_ID"]),
                        PERSON = reader["PERSON"]?.ToString(),
                        REF_BTK_NO = reader["REF_BTK_NO"]?.ToString(),
                        EVENT_DT = Convert.ToDateTime(reader["EVENT_DT"]),
                        EVENT_TIME = reader["EVENT_TIME"]?.ToString(),
                        CREATED_ON = Convert.ToDateTime(reader["CREATED_ON"]),
                        CREATED_BY = reader["CREATED_BY"] == DBNull.Value
                                     ? null
                                     : Convert.ToInt32(reader["CREATED_BY"]),
                        IS_ACK = reader["IS_ACK"]?.ToString(),
                        ACK_BY = reader["ACK_BY"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ACK_BY"]),
                        ACK_ON = reader["ACK_ON"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["ACK_ON"]),
                        CHALLAN_PR_ID = reader["CHALLAN_PR_ID"]?.ToString(),
                        CHALLANAMT = Convert.ToInt32(reader["CHALLANAMT"]),
                        REMARKS = reader["REMARKS"]?.ToString(),
                        CHALLAN_ROLE_ID = Convert.ToInt32(reader["CHALLAN_ROLE_ID"]),
                        PERSON_ADD = reader["PERSON_ADD"]?.ToString(),
                        LOCATION = reader["LOCATION"]?.ToString(),
                        FILE_PATH = reader["FILE_PATH"]?.ToString(),
                        CP_TYPE_ID = Convert.ToInt32(reader["CP_TYPE_ID"]),
                        IS_MAINT_BILL = reader["IS_MAINT_BILL"]?.ToString(),
                        MANUAL_BOOK = reader["MANUAL_BOOK"]?.ToString(),
                        ACTUAL_AMOUNT = Convert.ToInt32(reader["ACTUAL_AMOUNT"]),
                        IS_ANDROID = reader["IS_ANDROID"]?.ToString(),
                        IS_DISCONNECT = reader["IS_DISCONNECT"]?.ToString(),
                        APP_VERSION = reader["APP_VERSION"]?.ToString(),
                        CHL_COUNT = reader["CHL_COUNT"] == DBNull.Value ? 1 : Convert.ToInt32(reader["CHL_COUNT"]),
                        CHALLAN_CATEGORY = reader["CHALLAN_CATEGORY"]?.ToString(),
                        CHALLAN_CALCULATED_AMT = Convert.ToInt32(reader["CHALLAN_CALCULATED_AMT"]),
                        CHALLAN_CATEGORY_ID = Convert.ToInt32(reader["CHALLAN_CATEGORY_ID"]),
                        REG_NUMBER = reader["REG_NUMBER"]?.ToString()
                    });
                }

                return challanList;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<int> CheckRegNo(string regNo)
        {

            var connStr = _configuration.GetConnectionString("ChallanConnection");

            using var conn = new OracleConnection(connStr);
            using var cmd = new OracleCommand(@"
        SELECT COUNT(*) 
        FROM CHALLAN_MST 
        WHERE REG_NUMBER = :regno 
        AND EVENT_DT BETWEEN (SYSDATE-366) AND SYSDATE", conn);

            cmd.Parameters.Add(new OracleParameter("regno", regNo));

            await conn.OpenAsync();

            var result = await cmd.ExecuteScalarAsync();
            int count = Convert.ToInt32(result);

            return count;
        }

    }
}
