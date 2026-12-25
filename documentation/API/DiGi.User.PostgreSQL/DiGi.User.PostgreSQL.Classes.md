#### [DiGi\.User\.PostgreSQL](DiGi.User.PostgreSQL.Overview.md 'DiGi\.User\.PostgreSQL\.Overview')

## DiGi\.User\.PostgreSQL\.Classes Namespace
### Classes

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter'></a>

## UserPostgreSQLConverter Class

Provides functionality to convert and manage [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities within a PostgreSQL database,
implementing the [IUserPostgreSQLConverter](DiGi.User.PostgreSQL.Interfaces.md#DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLConverter 'DiGi\.User\.PostgreSQL\.Interfaces\.IUserPostgreSQLConverter') interface\.

The natural key of a user is its unique email. Writes are upserts against that key, so storing
            a user read back from the database replaces its own row rather than creating a duplicate.

```csharp
public class UserPostgreSQLConverter : DiGi.PostgreSQL.Classes.PostgreSQLConverter<DiGi.User.Classes.User>, DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLConverter, DiGi.PostgreSQL.Interfaces.IPostgreSQLConverter, DiGi.PostgreSQL.Interfaces.IPostgreSQLObject, DiGi.Core.Interfaces.IObject, DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLObject
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconverter-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconverter-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverter\`1') → UserPostgreSQLConverter

Implements [IUserPostgreSQLConverter](DiGi.User.PostgreSQL.Interfaces.md#DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLConverter 'DiGi\.User\.PostgreSQL\.Interfaces\.IUserPostgreSQLConverter'), [DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLConverter](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.interfaces.ipostgresqlconverter 'DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLConverter'), [DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLObject](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.interfaces.ipostgresqlobject 'DiGi\.PostgreSQL\.Interfaces\.IPostgreSQLObject'), [DiGi\.Core\.Interfaces\.IObject](https://learn.microsoft.com/en-us/dotnet/api/digi.core.interfaces.iobject 'DiGi\.Core\.Interfaces\.IObject'), [IUserPostgreSQLObject](DiGi.User.PostgreSQL.Interfaces.md#DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLObject 'DiGi\.User\.PostgreSQL\.Interfaces\.IUserPostgreSQLObject')
### Constructors

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UserPostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData)'></a>

## UserPostgreSQLConverter\(ConnectionData\) Constructor

Initializes a new instance of the [UserPostgreSQLConverter](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter') class\.

```csharp
public UserPostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData? connectionData);
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UserPostgreSQLConverter(DiGi.PostgreSQL.Classes.ConnectionData).connectionData'></a>

`connectionData` [DiGi\.PostgreSQL\.Classes\.ConnectionData](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.connectiondata 'DiGi\.PostgreSQL\.Classes\.ConnectionData')

The [DiGi\.PostgreSQL\.Classes\.ConnectionData](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.connectiondata 'DiGi\.PostgreSQL\.Classes\.ConnectionData') containing database connection settings\.
### Properties

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.TableName'></a>

## UserPostgreSQLConverter\.TableName Property

Gets the name of the database table associated with users\.

```csharp
public static string TableName { get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')
### Methods

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.AddAssistantUsageAsync\(NpgsqlConnection, string, bool, int, long, int, CancellationToken\) Method

Asynchronously adds messages and tokens to an account's assistant usage of today and answers with the totals of that day, in one statement: the day's row is inserted when it is missing, with the added numbers as the totals, and added to when it exists\. A missing row counts as 0\.

Own models and the operator's models are counted in separate rows ([ownModel](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).ownModel 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.AddAssistantUsageAsync\(Npgsql\.NpgsqlConnection, string, bool, int, long, int, System\.Threading\.CancellationToken\)\.ownModel')), so a limit on one kind is not spent by the other. The day is today in UTC. A negative number is refused, so nobody can win room with it.

After a successful add, rows older than [RetentionDays](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.AssistantUsage.RetentionDays 'DiGi\.User\.PostgreSQL\.Constants\.AssistantUsage\.RetentionDays') days are removed, so the table stays bounded without a scheduled sweep. Two adds at the same moment are both counted: the insert-or-add takes the row lock of the day and adds the second one on top of the first.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Classes.AssistantUsage?> AddAssistantUsageAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, bool ownModel, int messages, long tokens, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).ownModel'></a>

`ownModel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for a model the user connected and pays for; false for the operator's models\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).messages'></a>

`messages` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The messages to add; negative numbers are refused\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).tokens'></a>

`tokens` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The tokens to add; negative numbers are refused\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.AssistantUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantusage 'DiGi\.User\.Classes\.AssistantUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The totals of today for that kind of model, or null when nothing was added: an argument was missing, a number was negative, or the account does not exist\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.AddAssistantUsageAsync\(string, bool, int, long, int, CancellationToken\) Method

Asynchronously adds messages and tokens to the account's assistant usage of today and answers with the totals of that day, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Classes.AssistantUsage?> AddAssistantUsageAsync(string? email, bool ownModel, int messages, long tokens, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken).ownModel'></a>

`ownModel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for a model the user connected and pays for; false for the operator's models\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken).messages'></a>

`messages` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The messages to add; negative numbers are refused\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken).tokens'></a>

`tokens` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The tokens to add; negative numbers are refused\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.AddAssistantUsageAsync(string,bool,int,long,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.AssistantUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantusage 'DiGi\.User\.Classes\.AssistantUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The totals of today for that kind of model, or null when nothing was added\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.ChangePasswordAsync\(UserCredential, bool, int, CancellationToken\) Method

Stores a new password for an existing account, automatically managing the connection, and in the same
transaction moves `sessions_valid_from` and ends the account's personal access tokens unless they are
asked to be kept\. See [ChangePasswordAsync\(NpgsqlConnection, UserCredential, bool, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.ChangePasswordAsync\(Npgsql\.NpgsqlConnection, DiGi\.User\.Classes\.UserCredential, bool, int, System\.Threading\.CancellationToken\)')
for what the three do together and what a failure leaves behind\.

```csharp
public System.Threading.Tasks.Task<bool> ChangePasswordAsync(DiGi.User.Classes.UserCredential? userCredential, bool endAccessTokens, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).userCredential'></a>

`userCredential` [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')

The new credential of an existing account; its email names the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).endAccessTokens'></a>

`endAccessTokens` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to end the account's personal access tokens with the password; false to keep them\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the password was stored; false when an input or the account is missing, or there is no connection \- in which case nothing was changed\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.ChangePasswordAsync\(NpgsqlConnection, UserCredential, bool, int, CancellationToken\) Method

Stores a new password for an existing account and, in the same transaction, moves
`sessions_valid_from` to this moment and ends the account's personal access tokens \- the three things
setting a password does \(21 §5 point 6\)\. Built on [SetUserCredentialAsync\(NpgsqlConnection, UserCredential, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserCredentialAsync\(Npgsql\.NpgsqlConnection, DiGi\.User\.Classes\.UserCredential, int, System\.Threading\.CancellationToken\)'):
the same validation, the same create\-then\-act opening and the same three credential columns, extended with
the moment and the tokens so that one commit carries all of it\.

The three are one transaction: if any part fails, nothing of it is left behind - the password, the
            moment and the tokens stay exactly as they were, and the failure is logged and rethrown so the caller can
            say what did not happen. A caller that rolls back because the account does not exist answers false without
            an exception, as the write it is built on does.

Ending the tokens is the default; the caller keeps them only by asking for it (21 §5 point 6). The
            tokens are the rows of `user_access_tokens` of this account, marked revoked - the same mark a single
            revoke by id puts on one of them.

The value is written to the row, never kept in memory, so a session issued before this moment is
            refused after a restart as well as during a run.

```csharp
public static System.Threading.Tasks.Task<bool> ChangePasswordAsync(Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.User.Classes.UserCredential? userCredential, bool endAccessTokens, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).userCredential'></a>

`userCredential` [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')

The new credential of an existing account; its email names the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).endAccessTokens'></a>

`endAccessTokens` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to end the account's personal access tokens with the password; false to keep them\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the password was stored; false when an input or the account is missing \- in which case nothing was changed\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.ClearAsync\(int, CancellationToken\) Method

Asynchronously clears all records from the users table, managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> ClearAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the table was cleared successfully; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.ClearAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously clears all records from the users table\.

```csharp
public static System.Threading.Tasks.Task<bool> ClearAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ClearAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the table was cleared successfully; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateDatabaseAsync()'></a>

## UserPostgreSQLConverter\.CreateDatabaseAsync\(\) Method

Asynchronously creates the database this converter addresses, if it does not already exist\.

Connects to the server's maintenance database rather than to the one being created, and answers true when the database is already there, so it is safe to call on every write.

It has to run before anything else touches the server. A connection to an absent database does not fail on the statement - it fails to open at all, with `3D000 database does not exist`, so no write path gets far enough to create anything.

The write operations call this themselves. The read operations deliberately do not: answering a question must not bring a database into existence, and a read against a server that has none has nothing to report anyway.

```csharp
public System.Threading.Tasks.Task<bool> CreateDatabaseAsync();
```

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the database exists or was created; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.CreateTableAsync\(int, CancellationToken\) Method

Asynchronously creates the users table in the database if it does not already exist, managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> CreateTableAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the table was created successfully; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.CreateTableAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the users table in the database if it does not already exist\.

```csharp
public static System.Threading.Tasks.Task<bool> CreateTableAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the table was created successfully; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.DeleteOldAssistantUsageAsync\(int, CancellationToken\) Method

Asynchronously removes the assistant usage rows that are older than [RetentionDays](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.AssistantUsage.RetentionDays 'DiGi\.User\.PostgreSQL\.Constants\.AssistantUsage\.RetentionDays') days, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<int> DeleteOldAssistantUsageAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows removed, or \-1 when no connection could be established\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.DeleteOldAssistantUsageAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously removes the assistant usage rows that are older than [RetentionDays](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.AssistantUsage.RetentionDays 'DiGi\.User\.PostgreSQL\.Constants\.AssistantUsage\.RetentionDays') days\. Every add runs this, so the table stays bounded without a scheduled sweep; a sweep of its own may run it too\.

Rows of the last 90 days are kept, so the counts of a limit that looks back over the day and the hour stay complete. A table that does not exist yet is nothing to sweep and answers 0.

```csharp
public static System.Threading.Tasks.Task<int> DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows removed, or \-1 when the connection is null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.DeleteUserByEmailAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously deletes a user by their unique email\.

```csharp
public static System.Threading.Tasks.Task<int> DeleteUserByEmailAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user to delete\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows deleted, or \-1 if the connection is null or the email is empty\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.DeleteUserByEmailAsync\(string, int, CancellationToken\) Method

Asynchronously deletes a user by their unique email, managing the connection\.

```csharp
public System.Threading.Tasks.Task<int> DeleteUserByEmailAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user to delete\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserByEmailAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of rows deleted, or \-1 if a connection cannot be established or the email is empty\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.DeleteUserModelAsync\(NpgsqlConnection, string, Guid, int, CancellationToken\) Method

Asynchronously deletes a connection of an account with its encrypted key\.

```csharp
public static System.Threading.Tasks.Task<bool> DeleteUserModelAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner; a connection of another account is never matched\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a connection was deleted; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(string,System.Guid,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.DeleteUserModelAsync\(string, Guid, int, CancellationToken\) Method

Asynchronously deletes a connection of an account with its encrypted key, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> DeleteUserModelAsync(string? email, System.Guid id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(string,System.Guid,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(string,System.Guid,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteUserModelAsync(string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when a connection was deleted; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantAccessAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously reads which AI models the DiGi assistants may answer an account with\.

Denies by default: an account that does not exist, a value nobody knows, and a database whose users table predates the column each answer [DiGi\.User\.Enums\.AssistantAccess\.Off](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.off 'DiGi\.User\.Enums\.AssistantAccess\.Off'). A database that cannot be reached throws, and the caller has to treat that as Off too.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Enums.AssistantAccess> GetAssistantAccessAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The access; never [DiGi\.User\.Enums\.AssistantAccess\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.undefined 'DiGi\.User\.Enums\.AssistantAccess\.Undefined')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantAccessAsync\(string, int, CancellationToken\) Method

Asynchronously reads which AI models the DiGi assistants may answer an account with, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Enums.AssistantAccess> GetAssistantAccessAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The access; [DiGi\.User\.Enums\.AssistantAccess\.Off](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.off 'DiGi\.User\.Enums\.AssistantAccess\.Off') when there is no connection data\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantAccessesAsync\(int, CancellationToken\) Method

Asynchronously reads the assistant access of every account, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,DiGi.User.Enums.AssistantAccess>>?> GetAssistantAccessesAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The emails with their access, or null when there is no connection data\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantAccessesAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously reads the assistant access of every account as it is stored, ordered by email\.

An account nobody has chosen a value for yet answers [DiGi\.User\.Enums\.AssistantAccess\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.undefined 'DiGi\.User\.Enums\.AssistantAccess\.Undefined'), so the tray can name the accounts still without a value; every other value resolves as the deny-by-default reader does, and a value nobody knows reads as [DiGi\.User\.Enums\.AssistantAccess\.Off](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.off 'DiGi\.User\.Enums\.AssistantAccess\.Off'). What decides an account's access is [GetAssistantAccessAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.GetAssistantAccessAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)'), where Undefined counts as Off.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,DiGi.User.Enums.AssistantAccess>>?> GetAssistantAccessesAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; its users table has to be migrated \([CreateTableAsync\(int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.CreateTableAsync\(int, System\.Threading\.CancellationToken\)')\)\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantAccessesAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The emails with their stored access, or null when the connection is null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantSettingsAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously gives the effective value of every assistant setting key for one account, and where it comes from \(24 §1\): the operator's value for this account, else the one for everybody, else the default \- then the stricter of that and the account's own value\. The account's own value is kept as typed and counts only when it is strictly the stricter one, so it counts again when a raised limit passes it\.

Every key of the list in code answers, with its range beside the value, so a caller can show the limit, its range and the value the user typed without a second read. No row at a level means no value at that level; a stored value outside its range counts as the nearest end of the range and is logged at Error; a row whose value is NULL and a source nobody knows count as no value; a row of a key the list does not know is ignored.

A table that does not exist yet reads as no rows at all, because no row means no value at any level. A table that exists but cannot be read is an error to the caller and never a default: a limit that cannot be read must refuse the next message rather than open it (24 §7 rule 9). An account that does not exist reads the defaults, because it has no rows at any level.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.AssistantSettingResult>?> GetAssistantSettingsAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.AssistantSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantsettingresult 'DiGi\.User\.Classes\.AssistantSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One result per key of the list in code, or null when an argument was missing\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantSettingsAsync\(string, int, CancellationToken\) Method

Asynchronously gives the effective value of every assistant setting key for one account, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.AssistantSettingResult>?> GetAssistantSettingsAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantSettingsAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.AssistantSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantsettingresult 'DiGi\.User\.Classes\.AssistantSettingResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
One result per key of the list in code, or null when an argument was missing or no connection could be established\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantUsageAsync\(NpgsqlConnection, string, bool, int, CancellationToken\) Method

Asynchronously reads the account's assistant usage of today, for one kind of model\.

A missing row counts as 0: an account that has not used the assistant today has used no messages and no tokens, and a table that does not exist yet reads as no rows at all. A table that exists but cannot be read is an error to the caller and never a zero, because a count that cannot be reached must refuse the next message rather than open the limit (24 §7 rule 9).

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Classes.AssistantUsage?> GetAssistantUsageAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, bool ownModel, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).ownModel'></a>

`ownModel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for a model the user connected and pays for; false for the operator's models\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.AssistantUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantusage 'DiGi\.User\.Classes\.AssistantUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The totals of today for that kind of model \- zero for a missing row \- or null when an argument was missing\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(string,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetAssistantUsageAsync\(string, bool, int, CancellationToken\) Method

Asynchronously reads the account's assistant usage of today, for one kind of model, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Classes.AssistantUsage?> GetAssistantUsageAsync(string? email, bool ownModel, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(string,bool,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(string,bool,int,System.Threading.CancellationToken).ownModel'></a>

`ownModel` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True for a model the user connected and pays for; false for the operator's models\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetAssistantUsageAsync(string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.AssistantUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantusage 'DiGi\.User\.Classes\.AssistantUsage')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The totals of today for that kind of model, or null when an argument was missing or nothing could be read\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetExistingUserIdsAsync\(NpgsqlConnection, IEnumerable\<int\>, int, int, CancellationToken\) Method

Asynchronously reads which of the given identifiers exist as accounts, on an open connection, in batches\.

The answer is three-valued and the difference matters. An empty list is a read result: none of the
            identifiers exists. [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') means the read could not be made at all - no connection, no
            identifiers, a batch size that is not positive, or a users table that was never migrated. A caller that
            deletes the data of accounts reported missing has to keep the two apart, so a failed read is never
            published as an empty list, and a batch that fails after earlier batches succeeded discards them too.

Only the missing table is answered with [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'); every other database error is
            thrown, because a timeout, a dead connection or a permission problem says nothing about the accounts.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> GetExistingUserIdsAsync(Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<int>? ids, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; the read never creates or migrates the users table\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identifiers to look for; duplicates are read once\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of identifiers per statement\. A value of 0 or less makes the read impossible\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifiers that exist as accounts, in the order they were read; an empty list when none of them does; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the read could not be made\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetExistingUserIdsAsync\(IEnumerable\<int\>, int, int, CancellationToken\) Method

Asynchronously reads which of the given identifiers exist as accounts, automatically managing the connection\.

An empty list is a read result: none of the identifiers exists. [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') means the
            read could not be made - no connection data, no identifiers, a batch size that is not positive, or no
            users table - and a caller that deletes the data of accounts reported missing has to keep the two apart.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<int>?> GetExistingUserIdsAsync(System.Collections.Generic.IEnumerable<int>? ids, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).ids'></a>

`ids` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The identifiers to look for; duplicates are read once\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of identifiers per statement\. A value of 0 or less makes the read impossible\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetExistingUserIdsAsync(System.Collections.Generic.IEnumerable_int_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifiers that exist as accounts; an empty list when none of them does; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the read could not be made\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSessionsValidFromAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously reads when the sessions of an account became valid, by e\-mail: a token issued before this
moment is refused\. It is the only reading of the column this repository does \- the hosts feed it into the
seam of DiGi\.WebAPI\#7, which does the comparison and decides what a refusal means\.

NULL, a missing account and a value nobody knows each answer [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'), and null means
            <b>no session is ended</b>: an account that never had a password change keeps every session it has. That is
            the meaning the design gives an account without a value (21 §5 point 6), so the answer is never invented here.

A database error propagates rather than being read as null. Null says "no session is ended", and a
            caller that cannot reach the row must not be handed that as an answer - it is the caller's to refuse while
            the database is unreachable, which is the opposite direction from the fail-closed reads of the write routes.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<System.DateTimeOffset>> GetSessionsValidFromAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; its users table has to be migrated \([CreateTableAsync\(int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.CreateTableAsync\(int, System\.Threading\.CancellationToken\)')\)\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The moment the account's sessions became valid, in UTC; or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when no moment ends them\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSessionsValidFromAsync\(string, int, CancellationToken\) Method

Asynchronously reads when the sessions of an account became valid, by e\-mail, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<System.DateTimeOffset>> GetSessionsValidFromAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSessionsValidFromAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The moment the account's sessions became valid, in UTC; or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when no moment ends them, there is no connection, or the account does not exist\. A database error propagates\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSharedDataWriterAsync\(int, int, CancellationToken\) Method

Asynchronously reads whether an account may write shared data, automatically managing the connection\.

A database that cannot be reached answers false rather than throwing, so a broken connection is never mistaken for a yes.

```csharp
public System.Threading.Tasks.Task<bool> GetSharedDataWriterAsync(int id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(int,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may write shared data; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSharedDataWriterAsync\(NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously reads whether an account may write shared data\.

Denies by default: an account that does not exist, a value nobody knows, a database whose users table predates the column, and a database that cannot be reached each answer false, so the read never answers yes when the value cannot be established.

```csharp
public static System.Threading.Tasks.Task<bool> GetSharedDataWriterAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The id of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may write shared data; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSharedDataWriterAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously reads whether an account may write shared data\.

Denies by default: an account that does not exist, a value nobody knows, a database whose users table predates the column, and a database that cannot be reached each answer false, so the read never answers yes when the value cannot be established.

```csharp
public static System.Threading.Tasks.Task<bool> GetSharedDataWriterAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may write shared data; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSharedDataWriterAsync\(string, int, CancellationToken\) Method

Asynchronously reads whether an account may write shared data, automatically managing the connection\.

A database that cannot be reached answers false rather than throwing, so a broken connection is never mistaken for a yes.

This is the in-process read an in-process caller uses for the same value - the `user/shareddatawriter` route and the direct GIS write routes - so no second, more permissive reading of it is written beside this one.

```csharp
public System.Threading.Tasks.Task<bool> GetSharedDataWriterAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWriterAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the account may write shared data; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSharedDataWritersAsync\(int, CancellationToken\) Method

Asynchronously reads which accounts may write shared data, automatically managing the connection\.

Answers null when there is no connection data, so a caller's guard can decline to proceed the way it does for the assistant access listing.

A database error - a missing column, a missing table, a database that does not exist, a refused connection - is not caught here: it reaches the caller to be logged, and the caller applies the fail-closed rule of the feature. See the connection-taking form for why this read answers no value on failure.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,bool>>?> GetSharedDataWritersAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The emails with whether each may write shared data, ordered by email; or null when there is no connection data\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetSharedDataWritersAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously reads which accounts may write shared data, one row per account of the users table, ordered by email\.

Reads the stored value and never a default: an account with no row is simply absent from the listing, and a value stored as null reads as false.

Deliberately not the fail-closed answer of the single-account read: a listing has no account to fall back on, so a swallowed database error would report every account as off without a single value having been read. The error reaches the caller, which applies the rule of the feature - a listing that did not succeed means no account may write.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string,bool>>?> GetSharedDataWritersAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; its users table has to be migrated \([CreateTableAsync\(int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.CreateTableAsync(int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.CreateTableAsync\(int, System\.Threading\.CancellationToken\)')\)\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetSharedDataWritersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.Collections\.Generic\.KeyValuePair&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2 'System\.Collections\.Generic\.KeyValuePair\`2')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The emails with whether each may write shared data, ordered by email; or null when the connection is null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection,string,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokenEmailAsync\(NpgsqlConnection, string, string, int, CancellationToken\) Method

Asynchronously resolves the hash of a presented personal access token to the email of its owner, for one scope\.

Only an active token answers - not revoked, not expired, issued for exactly this scope - and only while its owner still exists. Everything else, a missing table included, answers null.

```csharp
public static System.Threading.Tasks.Task<string?> GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? tokenHash, string? scope, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection,string,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection,string,string,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the presented secret, as lowercase hex\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection,string,string,int,System.Threading.CancellationToken).scope'></a>

`scope` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The scope the calling route requires\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(Npgsql.NpgsqlConnection,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The owner's email, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(string,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokenEmailAsync\(string, string, int, CancellationToken\) Method

Asynchronously resolves the hash of a presented personal access token to the email of its owner, for one scope, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<string?> GetUserAccessTokenEmailAsync(string? tokenHash, string? scope, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(string,string,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the presented secret, as lowercase hex\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(string,string,int,System.Threading.CancellationToken).scope'></a>

`scope` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The scope the calling route requires\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenEmailAsync(string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The owner's email, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection,string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokenOwnerAsync\(NpgsqlConnection, string, IReadOnlyCollection\<string\>, int, CancellationToken\) Method

Asynchronously resolves the hash of a presented personal access token to the email of its owner and the description of the token, for any of the accepted scopes\.

Only an active token answers - not revoked, not expired, issued for exactly one of these scopes - and only while its owner still exists. Everything else, a missing table included, answers null.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<(string Email,DiGi.User.Classes.UserAccessToken UserAccessToken)>> GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? tokenHash, System.Collections.Generic.IReadOnlyCollection<string>? scopes, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection,string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection,string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the presented secret, as lowercase hex\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection,string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).scopes'></a>

`scopes` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The scopes the calling route accepts\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection,string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(Npgsql.NpgsqlConnection,string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The owner's email and the token description, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokenOwnerAsync\(string, IReadOnlyCollection\<string\>, int, CancellationToken\) Method

Asynchronously resolves the hash of a presented personal access token to the email of its owner and the description of the token, for any of the accepted scopes, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Nullable<(string Email,DiGi.User.Classes.UserAccessToken UserAccessToken)>> GetUserAccessTokenOwnerAsync(string? tokenHash, System.Collections.Generic.IReadOnlyCollection<string>? scopes, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the presented secret, as lowercase hex\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).scopes'></a>

`scopes` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The scopes the calling route accepts\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokenOwnerAsync(string,System.Collections.Generic.IReadOnlyCollection_string_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The owner's email and the token description, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokensAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously lists the active personal access tokens of a user \- not revoked, not expired \- newest first\. The hashes are never read\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.UserAccessToken>?> GetUserAccessTokensAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The token descriptions, an empty list when the user holds none or the table does not exist yet, or null when an argument is missing\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokensAsync\(string, int, CancellationToken\) Method

Asynchronously lists the active personal access tokens of a user, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.UserAccessToken>?> GetUserAccessTokensAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The token descriptions, or null when nothing could be read\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokensByScopesAsync\(NpgsqlConnection, IReadOnlyCollection\<string\>, Nullable\<int\>, int, CancellationToken\) Method

Gets the active personal access tokens of the given scopes with the accounts that own them: not revoked and not expired\.
The hash of a token is never read\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<(int UserId,string Email,DiGi.User.Classes.UserAccessToken UserAccessToken)>?> GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IReadOnlyCollection<string>? scopes, System.Nullable<int> userId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).scopes'></a>

`scopes` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The scopes\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for every account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The command timeout in seconds\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The tokens, newest first; empty when there is none; null without a connection or a scope\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserAccessTokensByScopesAsync\(IReadOnlyCollection\<string\>, Nullable\<int\>, int, CancellationToken\) Method

Gets the active personal access tokens of the given scopes with the accounts that own them, over a connection of its own\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<(int UserId,string Email,DiGi.User.Classes.UserAccessToken UserAccessToken)>?> GetUserAccessTokensByScopesAsync(System.Collections.Generic.IReadOnlyCollection<string>? scopes, System.Nullable<int> userId=null, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).scopes'></a>

`scopes` [System\.Collections\.Generic\.IReadOnlyCollection&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlycollection-1 'System\.Collections\.Generic\.IReadOnlyCollection\`1')

The scopes\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).userId'></a>

`userId` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The account, or null for every account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The command timeout in seconds\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserAccessTokensByScopesAsync(System.Collections.Generic.IReadOnlyCollection_string_,System.Nullable_int_,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The tokens, newest first; empty when there is none; null without a connection or a scope\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserByEmailAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously retrieves a user by their unique email\.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Classes.User?> GetUserByEmailAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') if found; otherwise, null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserByEmailAsync\(string, int, CancellationToken\) Method

Asynchronously retrieves a user by their unique email, managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Classes.User?> GetUserByEmailAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') if found; otherwise, null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserByIdAsync\(int, int, CancellationToken\) Method

Asynchronously retrieves a user by their surrogate identifier, managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Classes.User?> GetUserByIdAsync(int id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(int,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The surrogate identifier of the user\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') if found; otherwise, null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserByIdAsync\(NpgsqlConnection, int, int, CancellationToken\) Method

Asynchronously retrieves a user by their surrogate identifier\.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Classes.User?> GetUserByIdAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The surrogate identifier of the user\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByIdAsync(Npgsql.NpgsqlConnection,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') if found; otherwise, null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserCountAsync\(int, CancellationToken\) Method

Asynchronously retrieves the number of users stored in the database, managing the connection\.

```csharp
public System.Threading.Tasks.Task<int> GetUserCountAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of stored users, or \-1 if a connection cannot be established\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserCountAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously retrieves the number of users stored in the database\.

```csharp
public static System.Threading.Tasks.Task<int> GetUserCountAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCountAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The number of stored users, or \-1 if the connection is null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserCredentialAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously retrieves the stored password credential of a user by their unique email\.

The credential is read from its own columns rather than from the `object` payload, so it never travels
            with the [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') returned by the other read operations.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Classes.UserCredential?> GetUserCredentialAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential') if the user exists and has a complete credential; otherwise, null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserCredentialAsync\(string, int, CancellationToken\) Method

Asynchronously retrieves the stored password credential of a user by their unique email, managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Classes.UserCredential?> GetUserCredentialAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserCredentialAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential') if the user exists and has a complete credential; otherwise, null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserIdByEmailAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously reads the identifier of the account with an e\-mail, matched as [GetUserByEmailAsync\(NpgsqlConnection, string, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.GetUserByEmailAsync\(Npgsql\.NpgsqlConnection, string, int, System\.Threading\.CancellationToken\)') matches it\.

A missing users table answers null. Every other database error is thrown, because a timeout, a dead connection or a permission problem says nothing about the account.

```csharp
public static System.Threading.Tasks.Task<System.Nullable<int>> GetUserIdByEmailAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection; the read never creates or migrates the users table\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The e\-mail of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifier of the account, or null when there is no such account, no connection, a blank e\-mail or no users table\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserIdByEmailAsync\(string, int, CancellationToken\) Method

Asynchronously reads the identifier of the account with an e\-mail, managing the connection\.

A missing users table answers null. Every other database error is thrown, a database that does not exist included.

```csharp
public System.Threading.Tasks.Task<System.Nullable<int>> GetUserIdByEmailAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The e\-mail of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserIdByEmailAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The identifier of the account, or null when there is no such account, no connection data, a blank e\-mail or no users table\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserModelsAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously lists the AI models a user connected, in the order they were added\. The encrypted keys are never read\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.UserModel>?> GetUserModelsAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.UserModel](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodel 'DiGi\.User\.Classes\.UserModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The connections, an empty list when there are none or the table does not exist yet, or null when an argument is missing\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUserModelsAsync\(string, int, CancellationToken\) Method

Asynchronously lists the AI models a user connected, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.UserModel>?> GetUserModelsAsync(string? email, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUserModelsAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.UserModel](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodel 'DiGi\.User\.Classes\.UserModel')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The connections, or null when nothing could be read\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUsersAsync\(int, CancellationToken\) Method

Asynchronously retrieves all users from the database, managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.User>?> GetUsersAsync(int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities, or null if a connection cannot be established\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUsersAsync\(NpgsqlConnection, int, CancellationToken\) Method

Asynchronously retrieves all users from the database\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.User>?> GetUsersAsync(Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities, or null if the connection is null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUsersByEmailsAsync\(NpgsqlConnection, IEnumerable\<string\>, int, int, CancellationToken\) Method

Asynchronously retrieves users matching a collection of email addresses in batched queries\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.User>?> GetUsersByEmailsAsync(Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<string>? emails, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).emails'></a>

`emails` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of email addresses to retrieve\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of email addresses to query per batch\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of matching [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities, or null if the connection is null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUsersByEmailsAsync\(IEnumerable\<string\>, int, int, CancellationToken\) Method

Asynchronously retrieves users matching a collection of email addresses, managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.User>?> GetUsersByEmailsAsync(System.Collections.Generic.IEnumerable<string>? emails, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).emails'></a>

`emails` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of email addresses to retrieve\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of email addresses to query per batch\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByEmailsAsync(System.Collections.Generic.IEnumerable_string_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of matching [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities, or null if a connection cannot be established\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUsersByLastNameAsync\(NpgsqlConnection, string, int, CancellationToken\) Method

Asynchronously retrieves users matching the specified last name \(case\-insensitive search\)\.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.User>?> GetUsersByLastNameAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? lastName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).lastName'></a>

`lastName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last name or part of the last name to search for\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(Npgsql.NpgsqlConnection,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of matching [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities, or null if the connection is null or the name is empty\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.GetUsersByLastNameAsync\(string, int, CancellationToken\) Method

Asynchronously retrieves users matching the specified last name, managing the connection\.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<DiGi.User.Classes.User>?> GetUsersByLastNameAsync(string? lastName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(string,int,System.Threading.CancellationToken).lastName'></a>

`lastName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last name or part of the last name to search for\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.GetUsersByLastNameAsync(string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of matching [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities, or null if a connection cannot be established or the name is empty\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.InsertAsync\(NpgsqlConnection, IEnumerable\<User\>, int, int, CancellationToken\) Method

Asynchronously inserts or updates a collection of [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities in the database in batches\.

Users are upserted against the unique email key, so a user that is already stored has its row
            refreshed rather than duplicated. The `ON CONFLICT DO UPDATE` clause names its columns explicitly and the
            credential columns are not among them, so re-inserting a user leaves an existing password credential intact.

```csharp
public static System.Threading.Tasks.Task<System.Collections.Generic.List<string>> InsertAsync(Npgsql.NpgsqlConnection? npgsqlConnection, System.Collections.Generic.IEnumerable<DiGi.User.Classes.User>? users, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).users'></a>

`users` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of users to insert or update\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of users per batch command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command execution\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of user identifiers successfully inserted or updated\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.InsertAsync\(IEnumerable\<User\>, int, int, CancellationToken\) Method

Asynchronously inserts or updates a collection of [DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User') entities in the database, managing the connection\.

Users are upserted against the unique email key, and an existing password credential is left intact.

```csharp
public System.Threading.Tasks.Task<System.Collections.Generic.List<string>> InsertAsync(System.Collections.Generic.IEnumerable<DiGi.User.Classes.User>? users, int batchSize=1000, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).users'></a>

`users` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[DiGi\.User\.Classes\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.user 'DiGi\.User\.Classes\.User')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The collection of users to insert or update\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).batchSize'></a>

`batchSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of users per batch command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the command execution\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Collections\.Generic\.List&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1 'System\.Collections\.Generic\.List\`1')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A list of user identifiers successfully inserted or updated\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.InsertUserAccessTokenAsync\(NpgsqlConnection, string, UserAccessToken, string, int, int, CancellationToken\) Method

Asynchronously stores a new personal access token of a user \- its description and the SHA\-256 hash of its secret \- unless the user already holds the maximum number of active tokens\.

The count and the insert are one statement, so two concurrent requests cannot both pass the limit. A user that does not exist stores nothing (the email references `users`).

```csharp
public static System.Threading.Tasks.Task<bool> InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, DiGi.User.Classes.UserAccessToken? userAccessToken, string? tokenHash, int activeTokenCount_Maximum, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).userAccessToken'></a>

`userAccessToken` [DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')

The token description to store\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the token secret, as lowercase hex\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).activeTokenCount_Maximum'></a>

`activeTokenCount_Maximum` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most active \(not revoked, not expired\) tokens the user may hold, this one included\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the token was stored; false when an argument is missing, the user does not exist or already holds the maximum\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.InsertUserAccessTokenAsync\(string, UserAccessToken, string, int, int, CancellationToken\) Method

Asynchronously stores a new personal access token of a user, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> InsertUserAccessTokenAsync(string? email, DiGi.User.Classes.UserAccessToken? userAccessToken, string? tokenHash, int activeTokenCount_Maximum, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).userAccessToken'></a>

`userAccessToken` [DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')

The token description to store\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).tokenHash'></a>

`tokenHash` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The SHA\-256 hash of the token secret, as lowercase hex\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).activeTokenCount_Maximum'></a>

`activeTokenCount_Maximum` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most active tokens the user may hold, this one included\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserAccessTokenAsync(string,DiGi.User.Classes.UserAccessToken,string,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the token was stored; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.InsertUserModelAsync\(NpgsqlConnection, string, UserModel, UserModelKey, int, int, CancellationToken\) Method

Asynchronously adds an AI model to an account, never as its default and as not tested, unless the account already has the maximum number\.

The user row is locked for the count and the insert, so two concurrent requests cannot both pass the limit. The connection must not have an open transaction.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Enums.UserModelChange> InsertUserModelAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, DiGi.User.Classes.UserModel? userModel, DiGi.User.Classes.UserModelKey? userModelKey, int count_Maximum, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).userModel'></a>

`userModel` [DiGi\.User\.Classes\.UserModel](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodel 'DiGi\.User\.Classes\.UserModel')

The connection: for a cloud service with a provider, a key hint and [userModelKey](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).userModelKey 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.InsertUserModelAsync\(Npgsql\.NpgsqlConnection, string, DiGi\.User\.Classes\.UserModel, DiGi\.User\.Classes\.UserModelKey, int, int, System\.Threading\.CancellationToken\)\.userModelKey'); for the user's own computer with a machine and without a key\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).userModelKey'></a>

`userModelKey` [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')

The encrypted key, or null for the user's own computer\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).count_Maximum'></a>

`count_Maximum` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most connections the account may have, this one included\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.UserModelChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange 'DiGi\.User\.Enums\.UserModelChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.UserModelChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.done 'DiGi\.User\.Enums\.UserModelChange\.Done'), or why nothing was stored\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.InsertUserModelAsync\(string, UserModel, UserModelKey, int, int, CancellationToken\) Method

Asynchronously adds an AI model to an account, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Enums.UserModelChange> InsertUserModelAsync(string? email, DiGi.User.Classes.UserModel? userModel, DiGi.User.Classes.UserModelKey? userModelKey, int count_Maximum, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).userModel'></a>

`userModel` [DiGi\.User\.Classes\.UserModel](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodel 'DiGi\.User\.Classes\.UserModel')

The connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).userModelKey'></a>

`userModelKey` [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')

The encrypted key, or null for the user's own computer\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).count_Maximum'></a>

`count_Maximum` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The most connections the account may have, this one included\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertUserModelAsync(string,DiGi.User.Classes.UserModel,DiGi.User.Classes.UserModelKey,int,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.UserModelChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange 'DiGi\.User\.Enums\.UserModelChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.UserModelChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.done 'DiGi\.User\.Enums\.UserModelChange\.Done'), or why nothing was stored\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.ResetAssistantSettingAsync\(NpgsqlConnection, string, AssistantSettingSource, string, string, int, CancellationToken\) Method

Asynchronously takes one level's value of one assistant setting away, by deleting its row: the level falls back to the value above it, or to the default\. Resetting a level that already has no value is done and changes nothing\.

Every change is logged with the key, the source, the account id, the old value and the time (24 §7 rule 6); a reset that finds no row leaves no log line.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Enums.AssistantSettingChange> ResetAssistantSettingAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? key, DiGi.User.Enums.AssistantSettingSource source, string? email, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key, from the list in code\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).source'></a>

`source` [DiGi\.User\.Enums\.AssistantSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource 'DiGi\.User\.Enums\.AssistantSettingSource')

Who the value is for: [DiGi\.User\.Enums\.AssistantSettingSource\.Platform](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource.platform 'DiGi\.User\.Enums\.AssistantSettingSource\.Platform') for everybody without an account, [DiGi\.User\.Enums\.AssistantSettingSource\.Account](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource.account 'DiGi\.User\.Enums\.AssistantSettingSource\.Account') or [DiGi\.User\.Enums\.AssistantSettingSource\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource.user 'DiGi\.User\.Enums\.AssistantSettingSource\.User') for one account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account; empty only for the value for everybody\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator's note about the change, or null; logged with the line\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.AssistantSettingChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange 'DiGi\.User\.Enums\.AssistantSettingChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.AssistantSettingChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange.done 'DiGi\.User\.Enums\.AssistantSettingChange\.Done'), or why nothing was reset\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.ResetAssistantSettingAsync\(string, AssistantSettingSource, string, string, int, CancellationToken\) Method

Asynchronously takes one level's value of one assistant setting away, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Enums.AssistantSettingChange> ResetAssistantSettingAsync(string? key, DiGi.User.Enums.AssistantSettingSource source, string? email, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key, from the list in code\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).source'></a>

`source` [DiGi\.User\.Enums\.AssistantSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource 'DiGi\.User\.Enums\.AssistantSettingSource')

Who the value is for\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account; empty only for the value for everybody\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator's note about the change, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ResetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.AssistantSettingChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange 'DiGi\.User\.Enums\.AssistantSettingChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.AssistantSettingChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange.done 'DiGi\.User\.Enums\.AssistantSettingChange\.Done'), or why nothing was reset\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.RevokeUserAccessTokenAsync\(NpgsqlConnection, string, Guid, int, CancellationToken\) Method

Asynchronously revokes one personal access token of a user\. The token is matched by its identifier and its owner together, so a user can never revoke another user's token\.

```csharp
public static System.Threading.Tasks.Task<bool> RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the token\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an active token of that user was revoked; false when none matched, it was already revoked, or the table does not exist yet\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(string,System.Guid,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.RevokeUserAccessTokenAsync\(string, Guid, int, CancellationToken\) Method

Asynchronously revokes one personal access token of a user, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> RevokeUserAccessTokenAsync(string? email, System.Guid id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(string,System.Guid,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(string,System.Guid,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the token\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.RevokeUserAccessTokenAsync(string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an active token of that user was revoked; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetAssistantAccessAsync\(NpgsqlConnection, string, AssistantAccess, int, CancellationToken\) Method

Asynchronously sets which AI models the DiGi assistants may answer an existing account with, leaving every other column as it is\.

```csharp
public static System.Threading.Tasks.Task<bool> SetAssistantAccessAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, DiGi.User.Enums.AssistantAccess assistantAccess, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).assistantAccess'></a>

`assistantAccess` [DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')

The access; [DiGi\.User\.Enums\.AssistantAccess\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.undefined 'DiGi\.User\.Enums\.AssistantAccess\.Undefined') and unknown values are refused\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an existing account was changed; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetAssistantAccessAsync\(string, AssistantAccess, int, CancellationToken\) Method

Asynchronously sets which AI models the DiGi assistants may answer an existing account with, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> SetAssistantAccessAsync(string? email, DiGi.User.Enums.AssistantAccess assistantAccess, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).assistantAccess'></a>

`assistantAccess` [DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')

The access; [DiGi\.User\.Enums\.AssistantAccess\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.undefined 'DiGi\.User\.Enums\.AssistantAccess\.Undefined') and unknown values are refused\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantAccessAsync(string,DiGi.User.Enums.AssistantAccess,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an existing account was changed; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetAssistantSettingAsync\(NpgsqlConnection, string, AssistantSettingSource, string, long, string, int, CancellationToken\) Method

Asynchronously stores one value of one assistant setting key at one level: the value for everybody, the operator's value for one account, or the account's own value\.

A value outside the range of the key is refused with [DiGi\.User\.Enums\.AssistantSettingChange\.OutOfRange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange.outofrange 'DiGi\.User\.Enums\.AssistantSettingChange\.OutOfRange'), and the range itself is in the list in code, so the caller can name it in the refusal. The account's own value is refused with [DiGi\.User\.Enums\.AssistantSettingChange\.AboveAllowed](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange.aboveallowed 'DiGi\.User\.Enums\.AssistantSettingChange\.AboveAllowed') when it would be looser than the allowed one (the operator's value for this account, else the one for everybody, else the default); an equal value is kept as typed, and a stricter one never loses what it was typed as. The row is written in one insert-or-add, keeping the value before this change in `previous_value`.

Every change is logged with the key, the source, the account id, the old and the new value and the time (24 §7 rule 6). Writing the value that is already stored changes nothing and leaves no log line.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Enums.AssistantSettingChange> SetAssistantSettingAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? key, DiGi.User.Enums.AssistantSettingSource source, string? email, long value, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key, from the list in code\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).source'></a>

`source` [DiGi\.User\.Enums\.AssistantSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource 'DiGi\.User\.Enums\.AssistantSettingSource')

Who the value is for: [DiGi\.User\.Enums\.AssistantSettingSource\.Platform](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource.platform 'DiGi\.User\.Enums\.AssistantSettingSource\.Platform') for everybody without an account, [DiGi\.User\.Enums\.AssistantSettingSource\.Account](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource.account 'DiGi\.User\.Enums\.AssistantSettingSource\.Account') or [DiGi\.User\.Enums\.AssistantSettingSource\.User](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource.user 'DiGi\.User\.Enums\.AssistantSettingSource\.User') for one account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account; empty only for the value for everybody\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value to store, inside the range of the key\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator's note about the change, or null; stored with the row and logged with the line\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(Npgsql.NpgsqlConnection,string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.AssistantSettingChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange 'DiGi\.User\.Enums\.AssistantSettingChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.AssistantSettingChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange.done 'DiGi\.User\.Enums\.AssistantSettingChange\.Done'), or why nothing was stored\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetAssistantSettingAsync\(string, AssistantSettingSource, string, long, string, int, CancellationToken\) Method

Asynchronously stores one value of one assistant setting key at one level, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Enums.AssistantSettingChange> SetAssistantSettingAsync(string? key, DiGi.User.Enums.AssistantSettingSource source, string? email, long value, string? reason, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).key'></a>

`key` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The key, from the list in code\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).source'></a>

`source` [DiGi\.User\.Enums\.AssistantSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource 'DiGi\.User\.Enums\.AssistantSettingSource')

Who the value is for\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account; empty only for the value for everybody\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).value'></a>

`value` [System\.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System\.Int64')

The value to store, inside the range of the key\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The operator's note about the change, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetAssistantSettingAsync(string,DiGi.User.Enums.AssistantSettingSource,string,long,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.AssistantSettingChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange 'DiGi\.User\.Enums\.AssistantSettingChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.AssistantSettingChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingchange.done 'DiGi\.User\.Enums\.AssistantSettingChange\.Done'), or why nothing was stored\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetSharedDataWriterAsync\(NpgsqlConnection, string, bool, int, CancellationToken\) Method

Asynchronously sets whether an existing account may write shared data, leaving every other column as it is\.

Only `shared_data_writer` and the row's own `updated_at` stamp are written, so a concurrent change to any other column cannot be undone by this write.

Every successful change is written to the server log with the account and the time.

```csharp
public static System.Threading.Tasks.Task<bool> SetSharedDataWriterAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, bool sharedDataWriter, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).sharedDataWriter'></a>

`sharedDataWriter` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the account may write shared data; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(Npgsql.NpgsqlConnection,string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an existing account was changed; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(string,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetSharedDataWriterAsync\(string, bool, int, CancellationToken\) Method

Asynchronously sets whether an existing account may write shared data, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> SetSharedDataWriterAsync(string? email, bool sharedDataWriter, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(string,bool,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the account\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(string,bool,int,System.Threading.CancellationToken).sharedDataWriter'></a>

`sharedDataWriter` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True when the account may write shared data; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(string,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetSharedDataWriterAsync(string,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when an existing account was changed; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserCredentialAsync\(UserCredential, int, CancellationToken\) Method

Asynchronously stores the password credential of an existing user, managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> SetUserCredentialAsync(DiGi.User.Classes.UserCredential? userCredential, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).userCredential'></a>

`userCredential` [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')

The credential to store\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the credential was stored against an existing user; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserCredentialAsync\(NpgsqlConnection, UserCredential, int, CancellationToken\) Method

Asynchronously stores the password credential of an existing user\.

This updates and never inserts: the user row addressed by [DiGi\.User\.Classes\.UserCredential\.Email](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential.email 'DiGi\.User\.Classes\.UserCredential\.Email') must already
            exist, so a credential can never bring an otherwise unknown account into being.

```csharp
public static System.Threading.Tasks.Task<bool> SetUserCredentialAsync(Npgsql.NpgsqlConnection? npgsqlConnection, DiGi.User.Classes.UserCredential? userCredential, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).userCredential'></a>

`userCredential` [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')

The credential to store\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if the credential was stored against an existing user; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserModelDefaultAsync\(NpgsqlConnection, string, Guid, bool, int, CancellationToken\) Method

Asynchronously makes a connection the default of its account in place of any other, or takes the default away from it, so that new chats start with DiGi's model again\.

The connection must not have an open transaction.

```csharp
public static System.Threading.Tasks.Task<bool> SetUserModelDefaultAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, bool isDefault, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner; a connection of another account is never matched\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to make it the default; false to take the default away\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(Npgsql.NpgsqlConnection,string,System.Guid,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the connection exists; otherwise, false, and the default is unchanged\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(string,System.Guid,bool,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserModelDefaultAsync\(string, Guid, bool, int, CancellationToken\) Method

Asynchronously makes a connection the default of its account, or takes the default away from it, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> SetUserModelDefaultAsync(string? email, System.Guid id, bool isDefault, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(string,System.Guid,bool,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(string,System.Guid,bool,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(string,System.Guid,bool,int,System.Threading.CancellationToken).isDefault'></a>

`isDefault` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

True to make it the default; false to take the default away\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(string,System.Guid,bool,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelDefaultAsync(string,System.Guid,bool,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the connection exists; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserModelStatusAsync\(NpgsqlConnection, string, Guid, Nullable\<UserModelTestResult\>, Nullable\<DateTimeOffset\>, UserModelKey, string, int, CancellationToken\) Method

Asynchronously writes the status of one connection of an account in one statement: the outcome of its last test, the time it was last used and, when one is given, its key re\-encrypted with a newer secret\. Nothing else changes \- not its name, its service, its model, whether it is the default of the account nor when it was added \- and, unlike `UpdateUserModelAsync`, a new key leaves the stored test result and its time as they were\.

A key is written for a cloud connection only and only when its version is strictly higher than the stored one; a version that is not higher refuses the whole call with [DiGi\.User\.Enums\.UserModelChange\.KeyVersionNotHigher](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.keyversionnothigher 'DiGi\.User\.Enums\.UserModelChange\.KeyVersionNotHigher') and changes not one column of it.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Enums.UserModelChange> SetUserModelStatusAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, System.Nullable<DiGi.User.Enums.UserModelTestResult> userModelTestResult, System.Nullable<System.DateTimeOffset> used, DiGi.User.Classes.UserModelKey? userModelKey, string? keyHint, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner; a connection of another account is never matched\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelTestResult'></a>

`userModelTestResult` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.User\.Enums\.UserModelTestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodeltestresult 'DiGi\.User\.Enums\.UserModelTestResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The outcome of a test, or null to keep the stored one; its time of testing is the time of the database\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).used'></a>

`used` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the last use, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey'></a>

`userModelKey` [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')

The key encrypted with a newer secret, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).keyHint'></a>

`keyHint` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last characters of the new key; ignored without [userModelKey](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserModelStatusAsync\(Npgsql\.NpgsqlConnection, string, System\.Guid, System\.Nullable\<DiGi\.User\.Enums\.UserModelTestResult\>, System\.Nullable\<System\.DateTimeOffset\>, DiGi\.User\.Classes\.UserModelKey, string, int, System\.Threading\.CancellationToken\)\.userModelKey')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(Npgsql.NpgsqlConnection,string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.UserModelChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange 'DiGi\.User\.Enums\.UserModelChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.UserModelChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.done 'DiGi\.User\.Enums\.UserModelChange\.Done'), or why nothing was changed\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserModelStatusAsync\(string, Guid, Nullable\<UserModelTestResult\>, Nullable\<DateTimeOffset\>, UserModelKey, string, int, CancellationToken\) Method

Asynchronously writes the status of one connection of an account, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Enums.UserModelChange> SetUserModelStatusAsync(string? email, System.Guid id, System.Nullable<DiGi.User.Enums.UserModelTestResult> userModelTestResult, System.Nullable<System.DateTimeOffset> used, DiGi.User.Classes.UserModelKey? userModelKey, string? keyHint, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelTestResult'></a>

`userModelTestResult` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[DiGi\.User\.Enums\.UserModelTestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodeltestresult 'DiGi\.User\.Enums\.UserModelTestResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The outcome of a test, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).used'></a>

`used` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.DateTimeOffset](https://learn.microsoft.com/en-us/dotnet/api/system.datetimeoffset 'System\.DateTimeOffset')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The time of the last use, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey'></a>

`userModelKey` [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')

The key encrypted with a newer secret, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).keyHint'></a>

`keyHint` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last characters of the new key; ignored without [userModelKey](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserModelStatusAsync\(string, System\.Guid, System\.Nullable\<DiGi\.User\.Enums\.UserModelTestResult\>, System\.Nullable\<System\.DateTimeOffset\>, DiGi\.User\.Classes\.UserModelKey, string, int, System\.Threading\.CancellationToken\)\.userModelKey')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelStatusAsync(string,System.Guid,System.Nullable_DiGi.User.Enums.UserModelTestResult_,System.Nullable_System.DateTimeOffset_,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statements\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.UserModelChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange 'DiGi\.User\.Enums\.UserModelChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.UserModelChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.done 'DiGi\.User\.Enums\.UserModelChange\.Done'), or why nothing was changed\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserModelTestResultAsync\(NpgsqlConnection, string, Guid, UserModelTestResult, int, CancellationToken\) Method

Asynchronously stores the outcome of a test of a connection, with the time of the database\.

```csharp
public static System.Threading.Tasks.Task<bool> SetUserModelTestResultAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, DiGi.User.Enums.UserModelTestResult userModelTestResult, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner; a connection of another account is never matched\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).userModelTestResult'></a>

`userModelTestResult` [DiGi\.User\.Enums\.UserModelTestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodeltestresult 'DiGi\.User\.Enums\.UserModelTestResult')

The outcome\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(Npgsql.NpgsqlConnection,string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the outcome was stored; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserModelTestResultAsync\(string, Guid, UserModelTestResult, int, CancellationToken\) Method

Asynchronously stores the outcome of a test of a connection, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> SetUserModelTestResultAsync(string? email, System.Guid id, DiGi.User.Enums.UserModelTestResult userModelTestResult, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).userModelTestResult'></a>

`userModelTestResult` [DiGi\.User\.Enums\.UserModelTestResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodeltestresult 'DiGi\.User\.Enums\.UserModelTestResult')

The outcome\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserModelTestResultAsync(string,System.Guid,DiGi.User.Enums.UserModelTestResult,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the outcome was stored; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserNamesAsync\(NpgsqlConnection, string, string, string, int, CancellationToken\) Method

Asynchronously changes the first and last name of an existing user, leaving every other column as it is\.

Only the two name columns and the matching properties of the stored `object` document are written, in
            one statement: the level and the credential are never read back and rewritten, so a concurrent change to them
            cannot be undone by a name change (which [InsertAsync\(NpgsqlConnection, IEnumerable&lt;User&gt;, int, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.InsertAsync(Npgsql.NpgsqlConnection,System.Collections.Generic.IEnumerable_DiGi.User.Classes.User_,int,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.InsertAsync\(Npgsql\.NpgsqlConnection, System\.Collections\.Generic\.IEnumerable\<DiGi\.User\.Classes\.User\>, int, int, System\.Threading\.CancellationToken\)') would risk).
            A null name clears it. The values are stored as given; trimming and length limits are the caller's.

Like [SetUserCredentialAsync\(NpgsqlConnection, UserCredential, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserCredentialAsync\(Npgsql\.NpgsqlConnection, DiGi\.User\.Classes\.UserCredential, int, System\.Threading\.CancellationToken\)'), the user must already exist.

```csharp
public static System.Threading.Tasks.Task<bool> SetUserNamesAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, string? firstName, string? lastName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The active [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the user to change\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken).firstName'></a>

`firstName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new first name, or null to clear it\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken).lastName'></a>

`lastName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new last name, or null to clear it\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(Npgsql.NpgsqlConnection,string,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if an existing user was changed; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(string,string,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.SetUserNamesAsync\(string, string, string, int, CancellationToken\) Method

Asynchronously changes the first and last name of an existing user, managing the connection\.

```csharp
public System.Threading.Tasks.Task<bool> SetUserNamesAsync(string? email, string? firstName, string? lastName, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(string,string,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the user to change\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(string,string,string,int,System.Threading.CancellationToken).firstName'></a>

`firstName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new first name, or null to clear it\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(string,string,string,int,System.Threading.CancellationToken).lastName'></a>

`lastName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new last name, or null to clear it\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(string,string,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserNamesAsync(string,string,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The cancellation token\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True if an existing user was changed; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.UpdateUserModelAsync\(NpgsqlConnection, string, Guid, string, string, UserModelKey, string, int, CancellationToken\) Method

Asynchronously changes the name and the model of a connection and, when one is given, replaces its key\. A changed model or key clears the last test result\.

The kind, the service and the machine of a connection never change: the encrypted key is bound to the service. A key is accepted for a cloud service only; for the user's own computer it answers [DiGi\.User\.Enums\.UserModelChange\.NotFound](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.notfound 'DiGi\.User\.Enums\.UserModelChange\.NotFound').

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Enums.UserModelChange> UpdateUserModelAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, string? name, string? model, DiGi.User.Classes.UserModelKey? userModelKey, string? keyHint, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner; a connection of another account is never matched\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new name\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).model'></a>

`model` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new model\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey'></a>

`userModelKey` [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')

The new encrypted key, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).keyHint'></a>

`keyHint` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last characters of the new key; ignored without [userModelKey](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.UpdateUserModelAsync\(Npgsql\.NpgsqlConnection, string, System\.Guid, string, string, DiGi\.User\.Classes\.UserModelKey, string, int, System\.Threading\.CancellationToken\)\.userModelKey')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(Npgsql.NpgsqlConnection,string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.UserModelChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange 'DiGi\.User\.Enums\.UserModelChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.UserModelChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.done 'DiGi\.User\.Enums\.UserModelChange\.Done'), or why nothing was changed\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.UpdateUserModelAsync\(string, Guid, string, string, UserModelKey, string, int, CancellationToken\) Method

Asynchronously changes the name, the model and, when one is given, the key of a connection, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Enums.UserModelChange> UpdateUserModelAsync(string? email, System.Guid id, string? name, string? model, DiGi.User.Classes.UserModelKey? userModelKey, string? keyHint, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new name\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).model'></a>

`model` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The new model\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey'></a>

`userModelKey` [DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')

The new encrypted key, or null to keep the stored one\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).keyHint'></a>

`keyHint` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The last characters of the new key; ignored without [userModelKey](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).userModelKey 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.UpdateUserModelAsync\(string, System\.Guid, string, string, DiGi\.User\.Classes\.UserModelKey, string, int, System\.Threading\.CancellationToken\)\.userModelKey')\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UpdateUserModelAsync(string,System.Guid,string,string,DiGi.User.Classes.UserModelKey,string,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Enums\.UserModelChange](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange 'DiGi\.User\.Enums\.UserModelChange')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
[DiGi\.User\.Enums\.UserModelChange\.Done](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.usermodelchange.done 'DiGi\.User\.Enums\.UserModelChange\.Done'), or why nothing was changed\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.UseUserModelKeyAsync\(NpgsqlConnection, string, Guid, int, CancellationToken\) Method

Asynchronously reads the encrypted key of a cloud connection for one use and notes the time of that use\.

```csharp
public static System.Threading.Tasks.Task<DiGi.User.Classes.UserModelKey?> UseUserModelKeyAsync(Npgsql.NpgsqlConnection? npgsqlConnection, string? email, System.Guid id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner; a connection of another account is never matched\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(Npgsql.NpgsqlConnection,string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The encrypted key, or null when the account has no such connection or it has no key\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(string,System.Guid,int,System.Threading.CancellationToken)'></a>

## UserPostgreSQLConverter\.UseUserModelKeyAsync\(string, Guid, int, CancellationToken\) Method

Asynchronously reads the encrypted key of a cloud connection for one use and notes the time of that use, automatically managing the connection\.

```csharp
public System.Threading.Tasks.Task<DiGi.User.Classes.UserModelKey?> UseUserModelKeyAsync(string? email, System.Guid id, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(string,System.Guid,int,System.Threading.CancellationToken).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email of the owner\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(string,System.Guid,int,System.Threading.CancellationToken).id'></a>

`id` [System\.Guid](https://learn.microsoft.com/en-us/dotnet/api/system.guid 'System\.Guid')

The identifier of the connection\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(string,System.Guid,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.UseUserModelKeyAsync(string,System.Guid,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[DiGi\.User\.Classes\.UserModelKey](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodelkey 'DiGi\.User\.Classes\.UserModelKey')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
The encrypted key, or null\.

<a name='DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager'></a>

## UserPostgreSQLConverterManager Class

Manages the conversion processes specifically for User data within a PostgreSQL database context\.

```csharp
public class UserPostgreSQLConverterManager : DiGi.PostgreSQL.Classes.PostgreSQLConverterManager<DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLConverter>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager&lt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconvertermanager-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager\`1')[IUserPostgreSQLConverter](DiGi.User.PostgreSQL.Interfaces.md#DiGi.User.PostgreSQL.Interfaces.IUserPostgreSQLConverter 'DiGi\.User\.PostgreSQL\.Interfaces\.IUserPostgreSQLConverter')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/digi.postgresql.classes.postgresqlconvertermanager-1 'DiGi\.PostgreSQL\.Classes\.PostgreSQLConverterManager\`1') → UserPostgreSQLConverterManager