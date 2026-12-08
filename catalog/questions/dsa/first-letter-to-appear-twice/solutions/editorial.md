## Check previous letters for each position

For each position `i` in the string, look through all preceding characters at indices `0` through `i - 1`. If `s[i]` matches an earlier character, then position `i` is the second occurrence of `s[i]`. Because we process characters from left to right, the first index `i` that finds a match is the very first letter to appear twice.

Comparing each letter with preceding characters requires up to O(n²) checks in the worst case. Since `s` has at most 100 characters (and only 26 distinct letters), at most a few hundred comparisons occur, making this approach fast enough. Extra space is O(1).

## Record visited letters in a set

A faster method records characters as we iterate through the string. Maintain a set or boolean array of letters seen so far. For each letter `ch` in `s`:
1. If `ch` is already in the set, return `ch` immediately.
2. Otherwise, add `ch` to the set and continue.

Walk through `s = "kmpm"`:

| Index | Character | In seen set? | Action |
|---|---|---|---|
| 0 | `'k'` | No | Add `'k'` |
| 1 | `'m'` | No | Add `'m'` |
| 2 | `'p'` | No | Add `'p'` |
| 3 | `'m'` | Yes | Return `'m'` |

Because the alphabet contains only 26 lowercase English letters, the loop runs at most 27 iterations before finding a duplicate. Lookup and insertion take O(1) time. Thus, the time complexity is O(n) (or O(min(n, 26))) and the space complexity is O(1) since the set holds at most 26 entries.
