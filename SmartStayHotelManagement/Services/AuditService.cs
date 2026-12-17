using MySql.Data.MySqlClient;

namespace SmartStayHotelManagement.Services
{
    internal class AuditService
    {
        public bool AddLog(int actorId, int actorType, string entity, string entityId, string action, int actionStatus, string oldValue, string newValue, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(DbConfig.connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO audit_log (actor_id, actor_type, entity, entity_id, action, action_status, old_value, new_value) VALUES (@actorId, @actorType, @entity, @entityId, @action, @actionStatus, @oldValue, @newValue)";
                    using (MySqlCommand cmd = new(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@actorId", actorId);
                        cmd.Parameters.AddWithValue("@actorType", actorType);
                        cmd.Parameters.AddWithValue("@entity", entity);
                        cmd.Parameters.AddWithValue("@entityId", entityId);
                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@actionStatus", actionStatus);
                        cmd.Parameters.AddWithValue("@oldValue", oldValue);
                        cmd.Parameters.AddWithValue("@newValue", newValue);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Failed to add log..!" + Environment.NewLine + ex.Message;
                return false;
            }
        }
    }
}
