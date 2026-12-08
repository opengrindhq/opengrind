## Build a table of matches

Build a table where each cell holds the length of the longest common subsequence of a prefix of s and a prefix of t. If s is a subsequence of t, the longest common subsequence is all of s, so the bottom-right cell equals the length of s.

This takes O(n * m) time and O(n * m) space, where n is the length of s and m is the length of t. With at most 100 letters in s and 10,000 in t, that is about a million cells, so it runs fine.

## Cut t after each match

For each letter of s, look for it in the rest of t. If it is not there, stop with false. If it is, cut t just after that letter and continue. Each cut copies the rest of t, so this is O(n * m) time, with copies using O(m) space.

## Walk t once

Keep a position in s, starting at its first letter. Walk through t from left to right. Each time the letter of t matches the letter of s you need, move to the next letter of s. When you reach the end of s, the answer is yes.

Take `s = "gil"` and `t = "gxilq"`:

| Letter of t | Letter of s needed | Match? | Position in s after |
|---|---|---|---|
| g | g | yes | 1 |
| x | i | no | 1 |
| i | i | yes | 2 |
| l | l | yes | 3 |
| q | (done) | | 3 |

Position 3 is the length of s, so the answer is `true`. This is one pass over t, so O(n + m) time and O(1) space.

For the interview, the walk is the answer to give. The table shows that the problem has a common subsequence structure, but it spends far more memory than needed.
