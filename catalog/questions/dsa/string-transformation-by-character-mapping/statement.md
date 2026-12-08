Given two strings `source` and `target`, decide whether `source` can be turned into `target`.

One move picks a letter and replaces every occurrence of it in the current string with any lowercase English letter. Moves can be repeated any number of times, and each move acts on the whole string at once. A move never changes the length of the string, so strings of different lengths can never match.

Return `True` if some sequence of moves turns `source` into `target`, and `False` otherwise.

## Constraints

- `1 <= len(source) <= 10^5`
- `1 <= len(target) <= 10^5`
- Both strings use only lowercase English letters.
