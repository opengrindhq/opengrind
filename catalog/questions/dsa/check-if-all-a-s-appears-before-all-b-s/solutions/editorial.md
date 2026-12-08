## Compare every pair

Look at every pair of positions `i < j`. If `s[i]` is `b` and `s[j]` is `a`, the word is out of order. If no pair breaks the rule, the word is in order. This is correct. With at most 100 letters it is fast enough. It still checks about n²/2 pairs, so it takes O(n²) time and O(1) space.

## Flag the first b, then fail on any later a

Read the word from left to right and keep one flag that says whether a `b` has been seen. An `a` only causes trouble after a `b`, so when the flag is set and an `a` appears, the answer is `false`. Otherwise the scan goes on. If the scan reaches the end without that case, the word is in order.

Walk through `bab`:

| Index | Letter | Flag before | What happens |
|---|---|---|---|
| 0 | b | off | Set the flag. |
| 1 | a | on | An a after a b, so return false. |

The scan stops at index 1 and the answer is `false`. For `aabbb` the flag never meets an `a` after a `b`, so the answer is `true`.

This takes one pass over the word: O(n) time and O(1) space.
