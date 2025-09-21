
namespace QuanLySach
{
    internal class MyConnection
    {
        private string connectionString;

        public MyConnection(string connectionString)
        {
            this.connectionString = connectionString;
        }

        internal void Close()
        {
            throw new NotImplementedException();
        }

        internal void Open()
        {
            throw new NotImplementedException();
        }
    }
}