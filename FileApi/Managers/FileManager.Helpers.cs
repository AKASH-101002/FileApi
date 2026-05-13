namespace FileApi.Managers
{
    public partial class FileManager
    {
        private static string RemoveSpecialCharacters(string value)
        {
            return new string(value.Where(char.IsLetterOrDigit).ToArray());
        }
    }
}