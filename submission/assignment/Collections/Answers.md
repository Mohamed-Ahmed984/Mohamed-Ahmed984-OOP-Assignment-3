# Collections

## 2.1
IReadOnlyDictionary exposes lookup and iteration without Add, Remove or a writable indexer. A public API can offer price lookup without giving callers editing methods. A Dictionary also allows updates. A read-only view can still reflect changes by the owner.

SortedDictionary uses a balanced tree. It enumerates keys in comparer order and lookup takes O(log n). Dictionary uses hashing, with average O(1) lookup and no guaranteed key sort. Use the tree for a timetable that must stay ordered between insertions.

## 2.2
1. Dictionary — use the national ID as a direct lookup key.
2. HashSet — adding a duplicate tag has no effect.
3. List — grades retain insertion order and duplicates.
4. IReadOnlyDictionary — expose price lookup through a read-only contract.
5. SortedDictionary — start times stay ordered after insertions.
6. IEnumerable — an iterator can stop as soon as the caller stops.
