using System.Data;

namespace Thinktecture.EntityFrameworkCore.Data;

/// <summary>
/// Marks a data reader that has an appended input row-number column.
/// This is an internal API. It may be changed or removed without notice.
/// </summary>
public interface IBulkOperationRowNumberDataReader
{
   /// <summary>
   /// The default name of the temporary row-number column.
   /// </summary>
   const string DefaultColumnName = "__ThinktectureRowNumber";

   /// <summary>
   /// Gets the name of the temporary row-number column.
   /// </summary>
   string ColumnName { get; }
}

/// <summary>
/// Adds the zero-based input row number to an entity data reader.
/// This is an internal API. It may be changed or removed without notice.
/// </summary>
/// <typeparam name="T">Type of the entity.</typeparam>
public sealed class BulkOperationRowNumberDataReader<T> : IEntityDataReader<T>, IBulkOperationRowNumberDataReader
{
   /// <summary>
   /// Gets the name of the temporary row-number column.
   /// </summary>
   public string ColumnName { get; }

   private readonly IEntityDataReader<T> _reader;

   /// <summary>
   /// Initializes a new instance.
   /// </summary>
   /// <param name="reader">The entity data reader.</param>
   /// <param name="columnName">The name of the appended row-number column.</param>
   public BulkOperationRowNumberDataReader(IEntityDataReader<T> reader, string columnName)
   {
      ArgumentNullException.ThrowIfNull(reader);
      ArgumentException.ThrowIfNullOrWhiteSpace(columnName);

      _reader = reader;
      ColumnName = columnName;
   }

   /// <inheritdoc />
   public IReadOnlyList<PropertyWithNavigations> Properties => _reader.Properties;

   /// <inheritdoc />
   public int RowsRead => _reader.RowsRead;

   /// <inheritdoc />
   public int FieldCount => _reader.FieldCount + 1;

   /// <inheritdoc />
   public int GetPropertyIndex(PropertyWithNavigations property) => _reader.GetPropertyIndex(property);

   /// <inheritdoc />
   public IReadOnlyList<T> GetReadEntities() => _reader.GetReadEntities();

   /// <inheritdoc />
   public object? GetValue(int i) => i == _reader.FieldCount ? RowsRead - 1 : _reader.GetValue(i);

   /// <inheritdoc />
   public bool Read() => _reader.Read();

   /// <inheritdoc />
   public bool IsDBNull(int i) => i != _reader.FieldCount && _reader.IsDBNull(i);

   /// <inheritdoc />
   public void Dispose() => _reader.Dispose();

   object IDataRecord.this[int i] => GetValue(i)!;
   object IDataRecord.this[string name] => GetValue(((IDataRecord)this).GetOrdinal(name))!;
   int IDataReader.Depth => 0;
   int IDataReader.RecordsAffected => -1;
   bool IDataReader.IsClosed => false;
   void IDataReader.Close() => Dispose();
   string IDataRecord.GetName(int i) => i == _reader.FieldCount ? ColumnName : _reader.GetName(i);
   string IDataRecord.GetDataTypeName(int i) => i == _reader.FieldCount ? "int" : _reader.GetDataTypeName(i);
   Type IDataRecord.GetFieldType(int i) => i == _reader.FieldCount ? typeof(int) : _reader.GetFieldType(i);

   int IDataRecord.GetValues(object[] values)
   {
      var count = Math.Min(values.Length, FieldCount);

      for (var i = 0; i < count; i++)
         values[i] = GetValue(i)!;

      return count;
   }

   int IDataRecord.GetOrdinal(string name)
   {
      if (name == ColumnName)
         return _reader.FieldCount;

      return _reader.GetOrdinal(name);
   }

   bool IDataRecord.GetBoolean(int i) => (bool)GetValue(i)!;
   byte IDataRecord.GetByte(int i) => (byte)GetValue(i)!;
   long IDataRecord.GetBytes(int i, long fieldOffset, byte[]? buffer, int bufferOffset, int length) => throw new NotSupportedException();
   char IDataRecord.GetChar(int i) => (char)GetValue(i)!;
   long IDataRecord.GetChars(int i, long fieldOffset, char[]? buffer, int bufferOffset, int length) => throw new NotSupportedException();
   Guid IDataRecord.GetGuid(int i) => (Guid)GetValue(i)!;
   short IDataRecord.GetInt16(int i) => (short)GetValue(i)!;
   int IDataRecord.GetInt32(int i) => (int)GetValue(i)!;
   long IDataRecord.GetInt64(int i) => (long)GetValue(i)!;
   float IDataRecord.GetFloat(int i) => (float)GetValue(i)!;
   double IDataRecord.GetDouble(int i) => (double)GetValue(i)!;
   string IDataRecord.GetString(int i) => (string)GetValue(i)!;
   decimal IDataRecord.GetDecimal(int i) => (decimal)GetValue(i)!;
   DateTime IDataRecord.GetDateTime(int i) => (DateTime)GetValue(i)!;
   IDataReader IDataRecord.GetData(int i) => throw new NotSupportedException();
   DataTable IDataReader.GetSchemaTable() => throw new NotSupportedException();
   bool IDataReader.NextResult() => false;
}
