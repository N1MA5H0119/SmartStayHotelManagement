using MySql.Data.MySqlClient;
using SmartStayHotelManagement.Helpers;

namespace SmartStayHotelManagement.Services
{
    internal class AuthService
    {
        public bool adminLogin(string username, string password, out string errorMessage)
        {
            int adminId = 0, isActive = 0;
            string name = string.Empty, passwordHash = string.Empty;

            errorMessage = string.Empty;

            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(DbConfig.connectionString))
                    {
                        conn.Open();

                        string query = "SELECT admin_id, name, password_hash, is_active FROM admins WHERE username = @username";

                        AuditService audit = new AuditService();

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@username", username);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {

                                if (reader.Read())
                                {
                                    adminId = Convert.ToInt32(reader["admin_id"]);
                                    name = reader["name"].ToString();
                                    passwordHash = reader["password_hash"].ToString();
                                    isActive = Convert.ToInt32(reader["is_active"]);
                                }
                                //Username not found
                                else
                                {
                                    //Log
                                    if (!audit.AddLog(0, 1, "admins", username, "LOGIN", 2, "", $"Username: {username} not found", out string errorLoginFailed))
                                    {
                                        errorMessage = errorLoginFailed;
                                        return false;
                                    }

                                    //Error
                                    errorMessage = "Invalid Username or Password...!";
                                    return false;
                                }
                            }

                            //Deactivated Account
                            if (isActive == 0)
                            {
                                //Log
                                if (!audit.AddLog(adminId, 1, "admins", username, "LOGIN", 2, "", $"{name} tried to login to the deactivated account", out string errorInActive))
                                {
                                    errorMessage = errorInActive;
                                    return false;
                                }

                                //Error
                                errorMessage = "Account is deactivated...!";
                                return false;
                            }

                            //Invalid Password
                            if (!PasswordHasher.VerifyPassword(password, passwordHash))
                            {
                                //Log
                                if (!audit.AddLog(adminId, 1, "admins", username, "LOGIN", 2, "", $"{name} entered invalid password", out string errorInvalidPw))
                                {
                                    errorMessage = errorInvalidPw;
                                    return false;
                                }

                                //Error
                                errorMessage = "Invalid Username or Password...!";
                                return false;
                            }
                        }

                        //Add Session Details
                        LoginSession.userId = adminId;
                        LoginSession.username = username;
                        LoginSession.name = name;
                        LoginSession.role = "Admin";

                        //Log: User Logged In
                        if (!audit.AddLog(adminId, 1, "admins", username, "LOGIN", 1, "", $"{name} logged in", out string errorLogin))
                        {
                            errorMessage = errorLogin;
                            return false;
                        }

                        return true;
                    }
                }
                catch (Exception ex)
                {
                    errorMessage = "Error on seaching the admin table...!" + Environment.NewLine + ex.Message;
                    return false;
                }
            }
            else
            {
                errorMessage = "Username or Password can't be empty...!" + Environment.NewLine + "Enter valid credentials to login...!";
                return false;
            }
        }
    }
}
