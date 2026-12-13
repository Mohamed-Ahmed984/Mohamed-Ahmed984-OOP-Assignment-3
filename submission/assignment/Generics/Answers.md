# Generics

## Step 2
Both stores repeat the same list and four operations. Only the item type changes. Student has a name, while Course has a title and price.

## Step 3
CS1061: 'T' does not contain a definition for 'Id' and no accessible extension method 'Id' accepting a first argument of type 'T' could be found (are you missing a using directive or an assembly reference?)
An unrestricted T could be any type. The compiler has no guarantee that it has an Id.

## Step 7
String does not implement IHasId. The constraint rejects Store<string> at compile time.

## Common name
An in-memory generic repository. It offers the same storage operations for different entity types.
