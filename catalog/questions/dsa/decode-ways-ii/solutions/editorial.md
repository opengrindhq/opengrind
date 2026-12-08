## Walk every decoding one piece at a time

Start at the first character. Each piece is either one character that is a letter (a digit 1 to 9, with a star standing for any of them), or two characters forming a code from 10 to 26. Try every choice at each step, follow each path to the end of the string, and count the paths that get there.

This counts every decoding exactly once, so it is correct. But the number of decodings grows exponentially: each star has 9 choices, so a string of n stars has at least 9 to the power n decodings, and the splits add more. It is far too slow for long strings.

## Two running counts

The count for a prefix depends only on the two prefixes just shorter than it. Call the count for the prefix ending one character back `prev1`, and the count ending two characters back `prev2`. Scoring the new character `c`, after the character `p` before it:

- As a single letter, `c` adds `prev1` times its single-letter options: 9 for a star, 0 for a zero, and 1 otherwise.
- As the end of a two-digit code with `p`, it adds `prev2` times the number of valid codes `pc`.

The pair options are the only tricky part. A 1 before any digit makes a code, so it has 1 option, or 9 when the second character is a star. A 2 makes a code only for digits 0 to 6, so it has 1 option, or 6 for a star. A star before a digit has 2 options for digits 0 to 6 (the codes 1x and 2x) and 1 option for 7 to 9; before a star it has 15.

Walk through `1*1`. The prefix `1` has 1 way, and `1*` has 9 + 9 = 18.

| Prefix | Single letter | Pair | Ways |
|---|---|---|---|
| `1` | 1 | nothing before it | 1 |
| `1*` | 9 × 1 | 9 × 1 (11 to 19) | 18 |
| `1*1` | 1 × 18 | 2 × 1 (`*1` is 11 or 21) | 20 |

The answer is 20.

Each character does a fixed amount of work, so the time is O(n) and the space is O(1). Keep the counts modulo 10^9 + 7.
