namespace Memory
{
    public class Transaction : IDisposable
    {
        private bool _readOnly;
        private bool _committed;
        
        public Transaction(bool ReadOnly)
        {
            _readOnly = ReadOnly;
        }

        public void Put(byte[] key, byte[] value) { }
        public byte[] Get(byte[] key)
        {
            return null;
        }
        public void Delete(byte[] key)
        {

        }
        public void Commit()
        {

        }
        public void Rollback()
        {

        }
        public void Dispose()
        {
            if (!_committed && !_readOnly)
                Rollback();
        }
    }
}
