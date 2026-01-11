using Memory;

namespace User
{
    public interface IKvStore:IDisposable
    {
        //打开文件
        public void Open();
        //数据操作
        public bool Get(ReadOnlySpan<byte> key, out ReadOnlyMemory<byte> value);
        public void Put(ReadOnlySpan<byte> key, ReadOnlySpan<byte> value);
        public bool Delete(ReadOnlySpan<byte> key);
        //事务操作
        public void View(Action<Transaction> action);
        public void Update(Action<Transaction> action);
        public Transaction Begin(bool reaOnly = false);
    }
}
