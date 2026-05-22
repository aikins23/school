namespace kingdom_Preparatory_School_Management_System.Common
{
    /// <summary>
    /// Standardized result for service operations to avoid tuple compatibility issues.
    /// </summary>
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public ServiceResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static ServiceResult Ok(string message = "") => new ServiceResult(true, message);
        public static ServiceResult Failure(string message) => new ServiceResult(false, message);

        public void Deconstruct(out bool success, out string message)
        {
            success = Success;
            message = Message;
        }
    }

    /// <summary>
    /// Standardized result with a data payload.
    /// </summary>
    public class ServiceResult<T> : ServiceResult
    {
        public T Data { get; set; }

        public ServiceResult(bool success, string message, T data = default(T)) 
            : base(success, message)
        {
            Data = data;
        }

        public static ServiceResult<T> Ok(T data, string message = "") => new ServiceResult<T>(true, message, data);
        public new static ServiceResult<T> Failure(string message) => new ServiceResult<T>(false, message);

        public void Deconstruct(out bool success, out string message, out T data)
        {
            success = Success;
            message = Message;
            data = Data;
        }
    }
}
