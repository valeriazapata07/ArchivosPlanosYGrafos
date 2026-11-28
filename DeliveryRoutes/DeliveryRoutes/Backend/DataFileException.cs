
namespace Backend;

public class DataFileException : Exception
{
    public string FileName { get; }

    public IReadOnlyList<string> Errors { get; }

    public DataFileException(string fileName, IReadOnlyList<string> errors)
        : base($"Invalid data in {fileName}.")
    {
        FileName = fileName;
        Errors = errors;
    }
}