using MySql.Data.MySqlClient;
using SmartStayHotelManagement.Services;

namespace SmartStayHotelManagement.Helpers
{
    internal class AdminSeeder
    {
        string name = string.Empty,
            username = string.Empty,
            password = string.Empty,
            passwordHash = string.Empty;

        public bool seedAdmin(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    //Checks if there's any administrators registered to the system.
                    string query = "SELECT COUNT(*) FROM admins";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    int adminCount = Convert.ToInt32(cmd.ExecuteScalar());

                    //If there's no administrators registered to the system, default admininstrator user account added to the system.
                    if (adminCount == 0)
                    {
                        name = "AdminUser";
                        username = "Admin";
                        password = "admin123";
                        passwordHash = PasswordHasher.HashPassword(password);

                        int actorId, actorType, actionStatus;
                        string entity, action, oldValue, newValue;

                        actorId = 0;
                        actorType = 3;
                        action = "Register default admin account to the system.";
                        oldValue = "";

                        try
                        {
                            query = "INSERT INTO admins (name, username, password_hash) VALUES (@name, @username, @passwordHash)";
                            using (cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@name", name);
                                cmd.Parameters.AddWithValue("@username", username);
                                cmd.Parameters.AddWithValue("@passwordHash", passwordHash);

                                cmd.ExecuteNonQuery();
                            }

                            actionStatus = 1;
                            newValue = "Name - AdminUser, Username - Admin";
                        }
                        catch (Exception ex)
                        {
                            actionStatus = 2;

                            errorMessage = "Error while adding default admin user to the system...!" + Environment.NewLine + ex.Message;
                            return false;
                        }

                        if (GetDataForAuditLog(out string entityId, out string errorData))
                            entity = "Admins";
                        else
                        {
                            errorMessage = errorData;
                            return false;
                        }

                        AuditService audit = new AuditService();
                        if (audit.AddLog(actorId, actorType, entity, entityId, action, actionStatus, oldValue, newValue, out string errorLog))
                            return true;
                        else
                        {
                            errorMessage = errorLog;
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Error on seeding admin user...!" + Environment.NewLine + ex.Message;
                return false;
            }
        }

        public bool GetDataForAuditLog(out string entityId, out string errorMessage)
        {
            errorMessage = string.Empty;
            entityId = string.Empty;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    string query = "SELECT admin_id FROM admins WHERE username = @username";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);

                        entityId = Convert.ToString(cmd.ExecuteScalar());
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Error while loading data from admins table...!" + Environment.NewLine + ex.Message;
                return false;
            }
        }
    }
}
