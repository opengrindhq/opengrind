## Replay the history on every call

Keep the list of successful creates in order. On every call, replay that whole list from the start into a fresh table, checking each parent as it goes, then answer the create or read from the table. The rules are all met, because the table always matches the history. But each call replays every earlier create, so with up to 10,000 calls the total work is in the order of the number of calls times the number of entries. That is too slow for the largest test.

## Map from full path to value

Keep a map from each full path to its value. The root needs no entry, because it always exists. The parent of a path is the same text with its last name cut off, which is the text before the last slash. A create checks two things with lookups: the path is not already present, and its parent is present or is the root. Only then does it store the value and return true. A read is one lookup, and a path that is not in the map gives -1.

Each call costs time in the length of the path, which is at most 100 characters, plus one lookup. So the total is O(calls * L) time for paths of length L, with O(entries) space.

## Walkthrough

Take the first example:

- `create_path("/leaf", 1)`: the parent is the root, which is present, so the entry is stored and the answer is true.
- `create_path("/leaf/x", 2)`: the parent `/leaf` is present, so it is stored and the answer is true.
- `create_path("/a/b", 3)`: the parent `/a` is missing, so nothing is stored and the answer is false.
- The two reads return 1 and 2.
