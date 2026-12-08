## Read four at a time and copy what is needed

`read4` hands back up to four characters and says how many of them are real. Keep calling it into one four-slot buffer. From each answer, copy the first `count` characters, but never more than the characters still missing from `n`. Stop when you have `n` characters, or when a call returns 0, which means the file is finished.

Two details matter. A call that returns fewer than four characters is usually the end of the file, and those characters still belong in the answer, so copy them before stopping. And the slots past `count` hold leftovers or nothing, so never copy them.

On the first example, `file = "quartz9"` and `n = 5`:

| Call | read4 returns | Copied | Total |
|---|---|---|---|
| 1 | 4, `quar` | `quar` | 4 |
| 2 | 3, `tz9` | `t` (only 1 is needed) | 5 |

The loop stops at 5 with `quart` in the buffer, so the answer is 5.

Each call to `read4` brings in four characters, so the loop makes about `n / 4` calls and copies at most `n` characters. That is O(n) time and O(1) extra space beyond the four-slot buffer. For `n` up to 1,000 this is instant, so no other approach is needed to pass.
