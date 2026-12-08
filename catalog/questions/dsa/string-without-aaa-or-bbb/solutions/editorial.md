## Take the bigger pile

Build the string one letter at a time. At each step, take the letter with more copies left. That keeps the two piles close in size, so neither runs dry early. The only thing that can stop it is a third letter in a row. So if the last two letters already match the bigger letter, take the other letter instead.

This never gets stuck on a valid input. A forced switch happens only after two of the bigger letter in a row, and on valid counts the other pile still has a letter to give.

Walk through `a = 5`, `b = 3`:

| Step | Pick | String so far | Left (a, b) |
|---|---|---|---|
| 1 | a | a | 4, 3 |
| 2 | a | aa | 3, 3 |
| 3 | b (a would be a third a) | aab | 3, 2 |
| 4 | a | aaba | 2, 2 |
| 5 | a | aabaa | 1, 2 |
| 6 | b | aabaab | 1, 1 |
| 7 | a | aabaaba | 0, 1 |
| 8 | b | aabaabab | 0, 0 |

Each step writes one letter, so the loop runs `a + b` times: O(a + b) time. The output string is the only extra space: O(a + b).
