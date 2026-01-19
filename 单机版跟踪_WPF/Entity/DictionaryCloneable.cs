using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace 单机版跟踪_WPF
{
    [Serializable]
    public class DictionaryCloneable<TKey, TValue> : Dictionary<TKey, TValue>, IDictionary<TKey, TValue>, ICloneable
    {
        public DictionaryCloneable()
        {

        }

        //必须加上此构造函数,在反序列化时被调用，否则会报“未找到反序列化的类型对象的构造函数。”
        public DictionaryCloneable(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {

        }

        public object Clone()
        {
            System.Runtime.Serialization.Formatters.Binary.BinaryFormatter Formatter =
                new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter(null, new System.Runtime.Serialization.StreamingContext(System.Runtime.Serialization.StreamingContextStates.Clone));
            System.IO.MemoryStream stream = new System.IO.MemoryStream();
            Formatter.Serialize(stream, this);
            stream.Position = 0;
            object clonedObj = Formatter.Deserialize(stream);
            stream.Close();
            return clonedObj;
        }
    }
}
