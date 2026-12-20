#### [DiGi\.User\.PostgreSQL](DiGi.User.PostgreSQL.Overview.md 'DiGi\.User\.PostgreSQL\.Overview')

## DiGi\.User\.PostgreSQL\.Constants Namespace
### Classes

<a name='DiGi.User.PostgreSQL.Constants.AssistantUsage'></a>

## AssistantUsage Class

Provides the fixed numbers of the assistant usage table\.

```csharp
public static class AssistantUsage
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → AssistantUsage
### Fields

<a name='DiGi.User.PostgreSQL.Constants.AssistantUsage.RetentionDays'></a>

## AssistantUsage\.RetentionDays Field

The number of days a usage row is kept\. Older rows are removed by
[DeleteOldAssistantUsageAsync\(NpgsqlConnection, int, CancellationToken\)](DiGi.User.PostgreSQL.Classes.md#DiGi.User.PostgreSQL.Classes.UserPostgreSQLConverter.DeleteOldAssistantUsageAsync(Npgsql.NpgsqlConnection,int,System.Threading.CancellationToken) 'DiGi\.User\.PostgreSQL\.Classes\.UserPostgreSQLConverter\.DeleteOldAssistantUsageAsync\(Npgsql\.NpgsqlConnection, int, System\.Threading\.CancellationToken\)'),
which every add runs, so the table stays bounded without a scheduled sweep\. The number is agreed in the
documentation \(D116\) and is not a setting\.

```csharp
public const int RetentionDays = 90;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.PostgreSQL.Constants.FileName'></a>

## FileName Class

Provides constant values for PostgreSQL configuration file names\.

```csharp
public static class FileName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → FileName
### Fields

<a name='DiGi.User.PostgreSQL.Constants.FileName.CommonPasswords'></a>

## FileName\.CommonPasswords Field

The filename of the local list of common passwords a new password is refused when it appears in
\(21 §5 point 7\)\. One password per line, compared without regard to case; the source is
`files/CommonPasswords.txt` in this repository and it is packed into the assembly, so a host that
references this project by HintPath reads the same list and a build that lost it refuses every password
rather than quietly skipping the rule\.

```csharp
public const string CommonPasswords = "CommonPasswords.txt";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.FileName.PostgreSQL_Main'></a>

## FileName\.PostgreSQL\_Main Field

The filename of the main PostgreSQL configuration file\.

```csharp
public const string PostgreSQL_Main = "User_PostgreSQL_Main.conf";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.IndexName'></a>

## IndexName Class

Provides the names of the indexes the code recognises in a database error\.

```csharp
public static class IndexName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → IndexName
### Fields

<a name='DiGi.User.PostgreSQL.Constants.IndexName.UserModel_Name'></a>

## IndexName\.UserModel\_Name Field

The unique index over the account and the name of a connected AI model\.

```csharp
public const string UserModel_Name = "idx_user_model_name";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.Password'></a>

## Password Class

Provides the PBKDF2 parameters new password credentials are derived with\.

```csharp
public static class Password
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Password
### Fields

<a name='DiGi.User.PostgreSQL.Constants.Password.HashSize'></a>

## Password\.HashSize Field

The length in bytes of the derived key stored as the password hash\.

```csharp
public const int HashSize = 32;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.PostgreSQL.Constants.Password.Iterations'></a>

## Password\.Iterations Field

The number of PBKDF2\-HMAC\-SHA256 iterations a new credential is stretched over, per the OWASP password
storage guidance\.

This value applies to credentials being created. Verification uses the iteration count stored on the
            credential itself, so raising this number costs nothing to the credentials already written.

```csharp
public const int Iterations = 210000;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.PostgreSQL.Constants.Password.MaximumLength'></a>

## Password\.MaximumLength Field

The most characters a new password may have \(21 §5 point 7\)\. The bound keeps a submitted value
from costing the derivation an unbounded stretch\.

```csharp
public const int MaximumLength = 128;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.PostgreSQL.Constants.Password.MinimumLength'></a>

## Password\.MinimumLength Field

The fewest characters a new password may have \(21 §5 point 7\)\. No composition rule is applied:
length, the address and the common\-password list are the whole rule\.

```csharp
public const int MinimumLength = 12;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.PostgreSQL.Constants.Password.SaltSize'></a>

## Password\.SaltSize Field

The length in bytes of the random salt generated for a new credential\.

```csharp
public const int SaltSize = 16;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.User.PostgreSQL.Constants.TableName'></a>

## TableName Class

Provides constant values for database table names used in the PostgreSQL User system\.

```csharp
public static class TableName
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TableName
### Fields

<a name='DiGi.User.PostgreSQL.Constants.TableName.AssistantSetting'></a>

## TableName\.AssistantSetting Field

The name of the assistant setting table\. One row is one value of one assistant setting key, at one level: for everybody, the operator's value for one account, or the account's own value \([DiGi\.User\.Classes\.AssistantSettingResult](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantsettingresult 'DiGi\.User\.Classes\.AssistantSettingResult')\)\. No row means no value at that level\.

```csharp
public const string AssistantSetting = "assistant_setting";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.TableName.AssistantUsage'></a>

## TableName\.AssistantUsage Field

The name of the assistant usage table\. One row is one account's assistant usage of one kind of model on one day, in UTC \([DiGi\.User\.Classes\.AssistantUsage](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.assistantusage 'DiGi\.User\.Classes\.AssistantUsage')\); own models and the operator's models are counted in separate rows\.

```csharp
public const string AssistantUsage = "assistant_usage";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.TableName.User'></a>

## TableName\.User Field

The name of the user table\. One row is a single user, addressed by its unique email\.

```csharp
public const string User = "users";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.TableName.UserAccessToken'></a>

## TableName\.UserAccessToken Field

The name of the personal access token table\. One row is one token of a user: its SHA\-256 hash, never the secret, with its name, scope, expiry and revocation \([DiGi\.User\.Classes\.UserAccessToken](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.useraccesstoken 'DiGi\.User\.Classes\.UserAccessToken')\)\.

```csharp
public const string UserAccessToken = "user_access_tokens";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.User.PostgreSQL.Constants.TableName.UserModel'></a>

## TableName\.UserModel Field

The name of the table of the AI models connected by users\. One row is one connection of a user, with its key only in encrypted form \([DiGi\.User\.Classes\.UserModel](https://learn.microsoft.com/en-us/dotnet/api/digi.user.classes.usermodel 'DiGi\.User\.Classes\.UserModel')\)\.

```csharp
public const string UserModel = "user_model";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')