## Sort the letters by their new positions

Pair each letter with its new position, so `("l", 2)`, `("e", 4)` and so on. Sort the pairs by position, then read the letters off in order. The letters come out in the right slots.

Sorting takes O(n log n) time. It needs O(n) space for the pairs.

## Put each letter straight into its position

Each letter already names its own slot. So make an empty result of the same length, and for each letter `s[i]`, write it into position `indices[i]`. Once every letter is written, join the result into a string.

Every letter is handled once, so the method takes O(n) time and O(n) space.

Take the first example, `s = "lemon"` with `indices = [2, 4, 1, 0, 3]`:

| Index `i` | Letter | Goes to | Result after |
|---|---|---|---|
| 0 | l | 2 | _ _ l _ _ |
| 1 | e | 4 | _ _ l _ e |
| 2 | m | 1 | _ m l _ e |
| 3 | o | 0 | o m l _ e |
| 4 | n | 3 | o m l n e |

Joined, the result is `"omlne"`.

With at most 100 letters, sorting is also fast enough here.
