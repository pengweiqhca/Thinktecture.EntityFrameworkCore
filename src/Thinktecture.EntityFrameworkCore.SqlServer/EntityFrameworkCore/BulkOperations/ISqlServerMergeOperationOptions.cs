namespace Thinktecture.EntityFrameworkCore.BulkOperations;

/// <summary>
/// Options for SQL Server 'MERGE' operation.
/// </summary>
public interface ISqlServerMergeOperationOptions
{
   /// <summary>
   /// Table hints for the MERGE command.
   /// </summary>
   List<SqlServerTableHintLimited> MergeTableHints { get; }

   /// <summary>
   /// Indication whether the <c>OUTPUT</c> rows should be written to a table variable before they are returned.
   /// Enable this when the target table has enabled triggers.
   /// Default is <c>false</c>.
   /// </summary>
   bool UseOutputInto => false;

   /// <summary>
   /// Options for the temp table used by the 'MERGE' command.
   /// </summary>
   SqlServerBulkOperationTempTableOptions TempTableOptions { get; }
}
