using System.Data;
using System.Reflection;

namespace Model.MasterAppSettings
{
    /// <summary>
    /// Generic helpers to convert C# objects/lists into DataTables (for SQL table-valued parameters).
    /// Module specific converters are added here as modules are created.
    /// </summary>
    public class ListDataTableConversion
    {
        /// <summary>
        /// Converts an array of integers into a DataTable (ID, KeyID, Name); each integer goes in the "ID" column.
        /// </summary>
        public static DataTable ConvertIntegerArrayToDataTable(int[] integerArray)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("KeyID", typeof(string));
            dataTable.Columns.Add("Name", typeof(string));
            if (integerArray != null)
            {
                foreach (var value in integerArray)
                {
                    DataRow row = dataTable.NewRow();
                    row["ID"] = value;
                    dataTable.Rows.Add(row);
                }
            }
            return dataTable;
        }

        /// <summary>
        /// Converts an array of strings into a DataTable (ID, KeyID, Name); each string goes in the "Name" column.
        /// </summary>
        public static DataTable ConvertStringArrayToDataTable(string[] stringArray)
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("KeyID", typeof(string));
            dataTable.Columns.Add("Name", typeof(string));
            if (stringArray != null)
            {
                foreach (var value in stringArray)
                {
                    DataRow row = dataTable.NewRow();
                    row["Name"] = value;
                    dataTable.Rows.Add(row);
                }
            }
            return dataTable;
        }

        public static List<Dictionary<string, object>> ConvertDataTableToList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }
            return list;
        }

        // Convert any object into data table
        public static DataTable ConvertObjectToDataTable<T>(T obj)
        {
            DataTable table = new DataTable(typeof(T).Name);
            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach (PropertyInfo prop in properties)
            {
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            DataRow row = table.NewRow();
            foreach (PropertyInfo prop in properties)
            {
                row[prop.Name] = prop.GetValue(obj) ?? DBNull.Value;
            }

            table.Rows.Add(row);
            return table;
        }

        // Convert any list into data table
        public static DataTable ConvertListToDataTable<T>(List<T> list)
        {
            DataTable dt = new DataTable();
            PropertyInfo[] props = typeof(T).GetProperties();

            foreach (PropertyInfo prop in props)
            {
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }
            if (list != null)
            {
                foreach (T item in list)
                {
                    DataRow row = dt.NewRow();
                    foreach (PropertyInfo prop in props)
                    {
                        row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                    }
                    dt.Rows.Add(row);
                }
            }
            return dt;
        }
    }
}
