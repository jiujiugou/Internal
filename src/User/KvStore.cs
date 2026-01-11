using Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User
{
    internal class KvStore:IKvStore
    {
        public void Open() 
        {

        }
        //数据操作
        public bool Get(ReadOnlySpan<byte> key, out ReadOnlyMemory<byte> value)
        {
            value = default;
            return false;
        }
        public void Put(ReadOnlySpan<byte> key, ReadOnlySpan<byte> value)
        {

        }
        public bool Delete(ReadOnlySpan<byte> key)
        {
            return false;
        }
        //事务操作
        public void View(Action<Transaction> action)
        {

        }
        public void Update(Action<Transaction> action)
        {

        }
        public Transaction Begin(bool reaOnly = false)
        {
            return null;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
