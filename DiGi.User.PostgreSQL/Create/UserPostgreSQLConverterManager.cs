using DiGi.PostgreSQL.Classes;
using DiGi.User.PostgreSQL.Classes;
using System.IO;
using System.Reflection;

namespace DiGi.User.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a <see cref="UserPostgreSQLConverterManager"/> with all PostgreSQL converters registered.
        /// Reads the connection configuration from the <c>PostgreSQL_Main</c> file in <paramref name="directory"/>, or in the directory of this assembly when none is given.
        /// <para>A WebAPI extension passes its own folder. The service host loads every extension into one load context, so this shared assembly is loaded once, from the first extension folder that ships it - which need not be the folder that holds the configuration (DiGi-Organization/DiGi.User.WebAPI#12).</para>
        /// <para>
        /// IMPORTANT: Every converter consumed by a User WebAPI controller MUST be registered here.
        /// The WebAPI <c>InitializeAsync</c> reads converters from the returned manager and adds them to the DI container.
        /// A missing registration causes the controller's converter dependency to be <see langword="null"/>,
        /// resulting in a 500 Internal Server Error at runtime.
        /// </para>
        /// </summary>
        /// <param name="directory">The directory that holds the configuration file; null uses the directory of this assembly.</param>
        /// <returns>A configured <see cref="UserPostgreSQLConverterManager"/> if successful - with no converter when the directory holds no usable configuration; null when the directory does not exist.</returns>
        public static UserPostgreSQLConverterManager? UserPostgreSQLConverterManager(string? directory = null)
        {
            string? directory_Configuration = string.IsNullOrWhiteSpace(directory) ? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) : directory;
            if (string.IsNullOrWhiteSpace(directory_Configuration) || !Directory.Exists(directory_Configuration))
            {
                return null;
            }

            UserPostgreSQLConverterManager result = new();

            string path = Path.Combine(directory_Configuration, Constants.FileName.PostgreSQL_Main);
            if (!string.IsNullOrWhiteSpace(path) && Path.Exists(path) && DiGi.PostgreSQL.Create.PostgreSQLConfigurationFile(path) is PostgreSQLConfigurationFile postgreSQLConfigurationFile_Main)
            {
                ConnectionData? connectionData = DiGi.PostgreSQL.Create.ConnectionData(postgreSQLConfigurationFile_Main);
                if (connectionData is not null)
                {
                    result.Add(new UserPostgreSQLConverter(connectionData), postgreSQLConfigurationFile_Main);
                }
            }

            return result;
        }
    }
}
