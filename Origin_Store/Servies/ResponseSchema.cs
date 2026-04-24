namespace Origin_Store.Servies
{
    public class ResponseSchema
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public object? Data { get; set; } = null;

        //public ResponseSchema()
        //{

        //}
        //public ResponseSchema(string status, string message, object? data=null)
        //{
        //    Status = status;
        //    Message = message;
        //    Data = data;
        //}
    }
}
