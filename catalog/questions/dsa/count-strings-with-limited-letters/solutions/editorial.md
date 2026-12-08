## Try every string

Each position can hold a, b or c, so there are `3^n` strings. Check each one: count its b's and c's, and keep it if they fit the limits. That is correct, but it takes `O(n * 3^n)` time, which is fine for very small n and hopeless at 3000. Space is `O(n)` for the string being checked.

## Keep a table of counts

Only the number of b's and c's matters, so track how many strings of the length so far have each pair. The b count is 0 or 1, and the c count is 0, 1 or 2. That is six numbers.

Start with one empty string at (0, 0). For each new letter, an a keeps every pair as it is, a b moves a pair with b count 0 up to 1, and a c moves a pair with c count below 2 up by one. Reduce modulo 1000000007 at each step.

Walk through n = 3:

| Letters | (0,0) | (1,0) | (0,1) | (1,1) | (0,2) | (1,2) | Total |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 1 | 1 | 0 | 0 | 0 | 3 |
| 2 | 1 | 2 | 2 | 2 | 1 | 0 | 8 |
| 3 | 1 | 3 | 3 | 6 | 3 | 3 | 19 |

The final total, 19, is the answer for n = 3.

Each of the n steps does a fixed amount of work on six numbers, so the time is `O(n)` and the space is `O(1)`.
