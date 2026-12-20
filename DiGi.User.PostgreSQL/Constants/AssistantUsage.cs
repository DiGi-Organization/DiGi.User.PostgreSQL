namespace DiGi.User.PostgreSQL.Constants
{
    /// <summary>
    /// Provides the fixed numbers of the assistant usage table.
    /// </summary>
    public static class AssistantUsage
    {
        /// <summary>
        /// The number of days a usage row is kept. Older rows are removed by
        /// <see cref="DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection?, int, System.Threading.CancellationToken)"/>,
        /// which every add runs, so the table stays bounded without a scheduled sweep. The number is agreed in the
        /// documentation (D116) and is not a setting.
        /// </summary>
        public const int RetentionDays = 90;
    }
}
