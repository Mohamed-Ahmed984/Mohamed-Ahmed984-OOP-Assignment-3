# Dictionary choices

A price API can return an [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2). This limits the operations exposed through the return type. It does not freeze the source. Use a read-only wrapper over a copy if callers need a stable snapshot.

For sessions added at 11:00, 09:00 and 10:00, iterating a [SortedDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.sorteddictionary-2) gives 09:00, 10:00, 11:00 without a separate sort. For repeated ID searches, a [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2) avoids paying for sorted keys.
