#### [DiGi\.User\.PostgreSQL](DiGi.User.PostgreSQL.Overview.md 'DiGi\.User\.PostgreSQL\.Overview')

## DiGi\.User\.PostgreSQL Namespace
### Classes

<a name='DiGi.User.PostgreSQL.Create'></a>

## Create Class

Provides static extension methods on [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') for the data\-definition operations of the User schema\.

```csharp
public static class Create
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Create
### Methods

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantSetting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AssistantSetting\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the assistant setting table \([AssistantSetting](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.TableName.AssistantSetting 'DiGi\.User\.PostgreSQL\.Constants\.TableName\.AssistantSetting')\) when it does not exist, after the users table it references\.

One row is one value of one assistant setting key at one level, with the same columns as the settings table of DiGi.Node: `source` ([DiGi\.User\.Enums\.AssistantSettingSource](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantsettingsource 'DiGi\.User\.Enums\.AssistantSettingSource')) says who the value is for, `user_id` is the account (NULL only for the value for everybody), `value` and `previous_value` hold the new and the value before this change, `effective_at` is when the change starts (now, for the assistant limits), and `reason` is the operator's note. Deleting the user deletes its rows.

The unique key is `UNIQUE NULLS NOT DISTINCT (key, source, user_id)`, so one level holds at most one value per key and the value for everybody (user_id NULL) matches itself on an insert-or-add. No row means no value at that level; a reset deletes the row.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AssistantSetting(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantSetting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantSetting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantSetting(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the table exists afterwards; false when the connection is null\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantUsage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_AssistantUsage\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the assistant usage table \([AssistantUsage](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.TableName.AssistantUsage 'DiGi\.User\.PostgreSQL\.Constants\.TableName\.AssistantUsage')\) when it does not exist, after the users table it references\.

One row is one account's assistant usage of one kind of model on one day, in UTC: own models and the operator's models are counted in separate rows (`own_model`), so a limit on one kind is not spent by the other. The primary key `(user_id, day, own_model)` makes the daily add an insert-or-add against a known row, so two adds at the same moment are both counted. Deleting the user deletes the rows. Rows older than [RetentionDays](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.AssistantUsage.RetentionDays 'DiGi\.User\.PostgreSQL\.Constants\.AssistantUsage\.RetentionDays') days are removed by the add path; the column set is the one the documentation fixes (D116). Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_AssistantUsage(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantUsage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantUsage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_AssistantUsage(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the table exists afterwards; false when the connection is null\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_User(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_User\(this NpgsqlConnection, int, CancellationToken\) Method

Asynchronously creates the users table in the PostgreSQL database if it does not already exist, and brings an
existing table up to the current column set\.

Every statement is idempotent (`IF NOT EXISTS`), so the method is safe to run on every
            write and read path, mirroring the create-then-act pattern used by the converter.

The `ALTER TABLE ... ADD COLUMN IF NOT EXISTS` statements are the migration for databases whose users
            table predates the credential and level columns: `CREATE TABLE IF NOT EXISTS` alone does nothing to a table
            that already exists. A database is migrated only by a path that calls this method, which the converter's write
            operations do; a read against an unmigrated database fails with `42703 column does not exist`.

`assistant_access` ([DiGi\.User\.Enums\.AssistantAccess](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess 'DiGi\.User\.Enums\.AssistantAccess')) starts unset ([DiGi\.User\.Enums\.AssistantAccess\.Undefined](https://learn.microsoft.com/en-us/dotnet/api/digi.user.enums.assistantaccess.undefined 'DiGi\.User\.Enums\.AssistantAccess\.Undefined')) for every account and counts as Off; a value is stored when the operator chooses one in the GIS tray, so the tray can name the accounts still without a value (23 §8). Only when the column is added to an existing table do its owner-level accounts start with every model, so an owner who switches it off later stays off.

`shared_data_writer` (`boolean NOT NULL DEFAULT false`) is off for every account. Only when the column
            is added to an existing table do its owner-level accounts start on, so an owner the operator switches off later stays off.

`sessions_valid_from` (`timestamptz NULL`) is the single point that ends sessions: a token issued before
            it is refused. It starts as NULL for every account, existing ones included, and NULL means no session is ended - so a
            database that gains the column keeps the sessions it already has. It is moved to the moment of a password change by
            [ChangePasswordAsync\(NpgsqlConnection, UserCredential, bool, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection,DiGi.User.Classes.UserCredential,bool,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.ChangePasswordAsync\(Npgsql\.NpgsqlConnection, DiGi\.User\.Classes\.UserCredential, bool, int, System\.Threading\.CancellationToken\)'),
            which is what makes an older session refused after a restart: the value is read from the row, never from memory.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_User(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.TableAsync_User(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection') instance used to execute the command\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_User(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for the execution of the command\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_User(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken') to monitor for cancellation requests\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
A task that represents the asynchronous operation\. The task result is true if the table was created or brought up to the current column set; false only when the connection is null\. A statement\-level failure \- permissions, an object that collides with the DDL \- propagates as an [Npgsql\.NpgsqlException](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlexception 'Npgsql\.NpgsqlException') rather than returning false, so the caller reports what actually failed instead of a bare false that names nothing\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserAccessToken(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_UserAccessToken\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the personal access token table \([UserAccessToken](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.TableName.UserAccessToken 'DiGi\.User\.PostgreSQL\.Constants\.TableName\.UserAccessToken')\) and its indexes when they do not exist, after the users table it references\.

A row holds the SHA-256 hash of a token, never the secret: the hash is unique, so a presented token is resolved by one index lookup. The owner's email references `users(email)` with `ON DELETE CASCADE`, so deleting a user deletes every token of theirs, and a token can never outlive the account it acts for. Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_UserAccessToken(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserAccessToken(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserAccessToken(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserAccessToken(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the table exists afterwards; false when the connection is null\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserModel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken)'></a>

## Create\.TableAsync\_UserModel\(this NpgsqlConnection, int, CancellationToken\) Method

Creates the table of the AI models connected by users \([UserModel](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.TableName.UserModel 'DiGi\.User\.PostgreSQL\.Constants\.TableName\.UserModel')\) and its indexes when they do not exist, after the users table it references\.

A row of a cloud service holds the user's key only in encrypted form; the secret that opens it is on the web server. The check constraint keeps the two kinds apart: a cloud service has a provider and a key and no machine, a model on the user's own computer has a machine and no key. A name is unique within an account without regard to case, and an account has at most one default. Deleting the user deletes the rows. Every statement is idempotent.

```csharp
public static System.Threading.Tasks.Task<bool> TableAsync_UserModel(this Npgsql.NpgsqlConnection? npgsqlConnection, int commandTimeout=30, System.Threading.CancellationToken cancellationToken=default(System.Threading.CancellationToken));
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserModel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).npgsqlConnection'></a>

`npgsqlConnection` [Npgsql\.NpgsqlConnection](https://learn.microsoft.com/en-us/dotnet/api/npgsql.npgsqlconnection 'Npgsql\.NpgsqlConnection')

The open connection\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserModel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).commandTimeout'></a>

`commandTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout in seconds for each command\. A value of 0 disables the timeout\.

<a name='DiGi.User.PostgreSQL.Create.TableAsync_UserModel(thisNpgsql.NpgsqlConnection,int,System.Threading.CancellationToken).cancellationToken'></a>

`cancellationToken` [System\.Threading\.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System\.Threading\.CancellationToken')

The token that cancels the statement\.

#### Returns
[System\.Threading\.Tasks\.Task&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task-1 'System\.Threading\.Tasks\.Task\`1')  
True when the table exists afterwards; false when the connection is null\.

<a name='DiGi.User.PostgreSQL.Create.UserCredential(string,string)'></a>

## Create\.UserCredential\(string, string\) Method

Creates a [UserCredential\(string, string\)](DiGi.User.PostgreSQL.md#DiGi.User.PostgreSQL.Create.UserCredential(string,string) 'DiGi\.User\.PostgreSQL\.Create\.UserCredential\(string, string\)') for a password, deriving it with PBKDF2\-HMAC\-SHA256 over a freshly
generated random salt\.

The salt is random per call, so creating a credential twice for the same password yields two different
            hashes and neither reveals that the passwords match.

The credential is not stored by this method. Pass the result to
            [SetUserCredentialAsync\(UserCredential, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.SetUserCredentialAsync(DiGi.User.Classes.UserCredential,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.SetUserCredentialAsync\(DiGi\.User\.Classes\.UserCredential, int, System\.Threading\.CancellationToken\)') to write it against an existing user.

```csharp
public static DiGi.User.Classes.UserCredential? UserCredential(string? email, string? password);
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.UserCredential(string,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The email address of the user the credential belongs to\.

<a name='DiGi.User.PostgreSQL.Create.UserCredential(string,string).password'></a>

`password` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The plain text password to derive the credential from\.

#### Returns
[DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')  
The derived [UserCredential\(string, string\)](DiGi.User.PostgreSQL.md#DiGi.User.PostgreSQL.Create.UserCredential(string,string) 'DiGi\.User\.PostgreSQL\.Create\.UserCredential\(string, string\)'), or null when the email or the password is blank\.

<a name='DiGi.User.PostgreSQL.Create.UserPostgreSQLConverterManager(string)'></a>

## Create\.UserPostgreSQLConverterManager\(string\) Method

Creates a [UserPostgreSQLConverterManager\(string\)](DiGi.User.PostgreSQL.md#DiGi.User.PostgreSQL.Create.UserPostgreSQLConverterManager(string) 'DiGi\.User\.PostgreSQL\.Create\.UserPostgreSQLConverterManager\(string\)') with all PostgreSQL converters registered\.
Reads the connection configuration from the `PostgreSQL_Main` file in [directory](DiGi.User.PostgreSQL.md#DiGi.User.PostgreSQL.Create.UserPostgreSQLConverterManager(string).directory 'DiGi\.User\.PostgreSQL\.Create\.UserPostgreSQLConverterManager\(string\)\.directory'), or in the directory of this assembly when none is given\.

A WebAPI extension passes its own folder. The service host loads every extension into one load context, so this shared assembly is loaded once, from the first extension folder that ships it - which need not be the folder that holds the configuration (DiGi-Organization/DiGi.User.WebAPI#12).

IMPORTANT: Every converter consumed by a User WebAPI controller MUST be registered here.
The WebAPI `InitializeAsync` reads converters from the returned manager and adds them to the DI container.
A missing registration causes the controller's converter dependency to be [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null'),
resulting in a 500 Internal Server Error at runtime.

```csharp
public static DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager? UserPostgreSQLConverterManager(string? directory=null);
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Create.UserPostgreSQLConverterManager(string).directory'></a>

`directory` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The directory that holds the configuration file; null uses the directory of this assembly\.

#### Returns
[UserPostgreSQLConverterManager](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverterManager 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverterManager')  
A configured [UserPostgreSQLConverterManager\(string\)](DiGi.User.PostgreSQL.md#DiGi.User.PostgreSQL.Create.UserPostgreSQLConverterManager(string) 'DiGi\.User\.PostgreSQL\.Create\.UserPostgreSQLConverterManager\(string\)') if successful \- with no converter when the directory holds no usable configuration; null when the directory does not exist\.

<a name='DiGi.User.PostgreSQL.Query'></a>

## Query Class

```csharp
public static class Query
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Query
### Methods

<a name='DiGi.User.PostgreSQL.Query.IsPasswordAcceptable(string,string)'></a>

## Query\.IsPasswordAcceptable\(string, string\) Method

Reports whether a proposed new password may be stored, applying the whole rule of 21 §5 point 7 in one
place so the API and the tray refuse exactly the same passwords: at least
[MinimumLength](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.Password.MinimumLength 'DiGi\.User\.PostgreSQL\.Constants\.Password\.MinimumLength') and at most [MaximumLength](DiGi.User.PostgreSQL.Constants.md#DiGi.User.PostgreSQL.Constants.Password.MaximumLength 'DiGi\.User\.PostgreSQL\.Constants\.Password\.MaximumLength')
characters, no composition rule, refused when it contains the address of the account it is set for, and
refused when it is in the local list of common passwords\.

Existing passwords are not re-checked: the rule applies to a password being set, never to one already
            stored, so a password that was fine before this rule existed still signs in (21 §5 point 7).

The list is packed into this assembly rather than shipped beside it, so every host that sets a
            password reads the same one: a host that references this project by `HintPath` receives no sidecar
            file at all (`Coding - Host Dependencies.md` §2), and a list that is absent refuses every password.
            It is read on every call - a password is set rarely, so there is nothing to gain from keeping it in
            memory. The source of the list is `files/CommonPasswords.txt` in this repository: changing it means
            changing that file and rebuilding, so a change to what counts as a common password goes through a build
            like any other rule.

A list that cannot be read refuses the password and is logged as an error: the list is part of the
            rule, and a build that lost it must not quietly be running a weaker one.

```csharp
public static bool IsPasswordAcceptable(string? password, string? email);
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Query.IsPasswordAcceptable(string,string).password'></a>

`password` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The plain text password proposed\. This value can be null\.

<a name='DiGi.User.PostgreSQL.Query.IsPasswordAcceptable(string,string).email'></a>

`email` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The address of the account the password is set for; a password containing it is refused\. This value can be null, in which case that part of the rule cannot be applied\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the password may be stored; otherwise, false\.

<a name='DiGi.User.PostgreSQL.Query.IsPasswordValid(thisDiGi.User.Classes.UserCredential,string)'></a>

## Query\.IsPasswordValid\(this UserCredential, string\) Method

Determines whether a password matches a stored credential, deriving it with the iteration count recorded on
the credential and comparing the result in constant time\.

Every branch that is not an exact match denies: a null credential, a blank password, a credential
            missing its hash or salt, a non-positive iteration count, and malformed Base64 all return false.

A null credential is still verified against a fixed dummy salt before the answer is returned, so the
            time an unknown email takes to be rejected does not reveal that the account does not exist.

```csharp
public static bool IsPasswordValid(this DiGi.User.Classes.UserCredential? userCredential, string? password);
```
#### Parameters

<a name='DiGi.User.PostgreSQL.Query.IsPasswordValid(thisDiGi.User.Classes.UserCredential,string).userCredential'></a>

`userCredential` [DiGi\.User\.Classes\.UserCredential](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usercredential 'DiGi\.User\.Classes\.UserCredential')

The stored credential to verify against, or null when the user has none\.

<a name='DiGi.User.PostgreSQL.Query.IsPasswordValid(thisDiGi.User.Classes.UserCredential,string).password'></a>

`password` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The plain text password presented by the caller\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
True when the password derives to the stored hash; otherwise, false\.