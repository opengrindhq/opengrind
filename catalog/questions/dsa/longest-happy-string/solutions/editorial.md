## Add the most plentiful allowed letter

Keep the three counts. At each step, look at the letters in order of how many copies are left, most first. Skip a letter with no copies left. Skip a letter that would make three in a row, which is the case when the last two letters in the string are that same letter. Add the first letter that passes, and take one copy from its count. When no letter passes, the string is as long as it can be.

Take `a = 0, b = 3, c = 4`, where the answer is `cbcbcbc`:

| Counts left (b, c) | Allowed, most first | Added | String |
|---|---|---|---|
| 3, 4 | c, then b | c | c |
| 3, 3 | b, then c | b | cb |
| 2, 3 | c, then b | c | cbc |
| 2, 2 | b, then c | b | cbcb |
| 1, 2 | c, then b | c | cbcbc |
| 1, 1 | b, then c | b | cbcbcb |
| 0, 1 | c | c | cbcbcbc |

Each step adds one letter, so the loop runs once per copy used. With `a + b + c` letters in the answer, that is O(a + b + c) time. Only the output is stored, so the extra space is also O(a + b + c), with a fixed number of counters.
