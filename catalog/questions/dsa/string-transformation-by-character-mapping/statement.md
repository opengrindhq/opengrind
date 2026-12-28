You are given two strings, `source` and `target`. Return `true` if `source` can be turned into `target`, and `false` otherwise.

You change `source` in moves. One move picks a letter and replaces every occurrence of it in the current string with another lowercase English letter.

- You can make any number of moves, including none.
- A move always changes every occurrence of its letter, never only some of them.
- The new letter may already be in the string.
- A move never changes the length, so strings of different lengths can't be made equal.

<figure data-figure="question"></figure>

## Constraints

- `1 <= source.length <= 10^5`
- `1 <= target.length <= 10^5`
- Both strings use only lowercase English letters.
