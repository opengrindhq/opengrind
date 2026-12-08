You are given two strings, `source` and `target`. You may swap two characters that sit next to each other in `source`. Decide whether `source` can be turned into `target` this way.

Return the list of strings `source` goes through. Start with `source`, then add the string after each swap, until the last entry is `target`. Each entry must differ from the one before it by exactly one swap of adjacent characters. If `target` can't be reached, return an empty list. If the two strings already match, return a list holding only `source`.

Any valid sequence of swaps is accepted.

## Constraints

- `0 <= len(source) <= 50`
- `0 <= len(target) <= 50`
- Both strings use only lowercase English letters.
