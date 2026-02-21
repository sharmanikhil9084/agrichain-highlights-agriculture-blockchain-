namespace OrganicFoodSupply.Models
{
    public static class ErrorLogs
    {
       
        private static readonly string fileName = "ErrorLogs.txt";
        public static void LogError(Exception ex,string directoryPath)
        {
            try
            {
                string fullPath = Path.Combine(directoryPath, fileName);


                Directory.CreateDirectory(directoryPath);


                using (StreamWriter streamWriter = new StreamWriter(fullPath, true))
                {
                    streamWriter.WriteLine($"[{DateTime.Now}] Error: {ex.Message}");
                    streamWriter.WriteLine("-----------------------------------------------------------------------------------------------------");
                }
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"Failed to log error: {logEx.Message}");
            }
        }
    }
}
