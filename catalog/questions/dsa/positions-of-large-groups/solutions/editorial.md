## Linear scan of runs

We scan through the string while keeping a pointer to the beginning of the current run of identical characters.

Initialize `start = 0`. Iterate through indices `i` from `0` to `n` inclusive, where index `n` represents the boundary just after the string. At each index `i`:
- If `i == n` or `s[i] != s[start]`, the group of character `s[start]` has finished.
- The length of this group is `i - start`.
- If `i - start >= 3`, append `[start, i - 1]` to the result list.
- Update `start = i` to begin tracking the next group.

Handling index `n` cleanly captures the final run at the end of the string without needing separate post-loop checks.

### Walkthrough on `s = "baaaab"`

| Index `i` | Character `s[i]` | `start` | Condition `i == n` or `s[i] != s[start]` | Run length `i - start` | Action |
|---|---|---|---|---|---|
| 0 | `'b'` | 0 | False | - | Continue |
| 1 | `'a'` | 0 | True (`'a' != 'b'`) | 1 | Length `< 3`, reset `start = 1` |
| 2 | `'a'` | 1 | False | - | Continue |
| 3 | `'a'` | 1 | False | - | Continue |
| 4 | `'a'` | 1 | False | - | Continue |
| 5 | `'b'` | 1 | True (`'b' != 'a'`) | 4 | Length `>= 3`, append `[1, 4]`, reset `start = 5` |
| 6 | End (`n = 6`) | 5 | True (`i == 6`) | 1 | Length `< 3`, finish |

The resulting list of intervals is `[[1, 4]]`.

### Complexity

- **Time:** `O(n)` where `n` is the length of `s`, since each character is examined once.
- **Space:** `O(1)` auxiliary space beyond the output list.
