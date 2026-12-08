## Count the bits of each number

For each number from 0 to `n`, shift it right one place at a time. Each shift drops the lowest bit, and the loop adds the bits it sees. A number up to 100,000 has at most 17 bits, so the work is O(n log n) time and O(1) extra space beyond the answer. This is fast enough for these limits.

## Reuse the count for the number with its last bit removed

Shifting a number right drops its lowest bit. So the count for `i` is the count for `i >> 1`, plus the lowest bit of `i`. Each earlier entry is already in the answer, so each new entry costs one lookup: O(n) time and O(n) space for the answer.

Walking through `n = 6`:

| i | i >> 1 | Lowest bit | ans[i] |
|---|---|---|---|
| 0 | | | 0 |
| 1 | 0 | 1 | 0 + 1 = 1 |
| 2 | 1 | 0 | 1 + 0 = 1 |
| 3 | 1 | 1 | 1 + 1 = 2 |
| 4 | 2 | 0 | 1 + 0 = 1 |
| 5 | 2 | 1 | 1 + 1 = 2 |
| 6 | 3 | 0 | 2 + 0 = 2 |
