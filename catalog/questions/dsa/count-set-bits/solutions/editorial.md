## Count every number

Loop from 1 to n and add the set bits of each number. Counting one number is quick, but at n = 10^9 there are a billion numbers to visit: O(n log n) time, O(1) space. That is too slow at the top of the range.

## Count each place value

Take one place value, the bit worth `2^b`. Count from 0 to n, which has `n + 1` numbers; zero adds no bits, so this matches counting from 1. The column for `2^b` is 0 for `2^b` numbers, then 1 for `2^b` numbers, and the pattern repeats every `period = 2^(b+1)` numbers.

Whole repeats are `(n + 1) // period`, and each one gives `2^b` ones. The leftover of `(n + 1) % period` numbers adds `max(0, (n + 1) % period - 2^b)` more. Do this for every place value with `2^b <= n`, which is at most about 30 columns. Then take the remainder modulo 1000000007.

Walkthrough with n = 10, so `n + 1 = 11`:

| Place value | Period | Whole repeats | Ones from repeats | Leftover ones | Column total |
|---|---|---|---|---|---|
| 1 (bit 0) | 2 | 5 | 5 | 0 | 5 |
| 2 (bit 1) | 4 | 2 | 4 | 1 | 5 |
| 4 (bit 2) | 8 | 1 | 4 | 0 | 4 |
| 8 (bit 3) | 16 | 0 | 0 | 3 | 3 |

The columns add to 17, the answer for the first example. Complexity: O(log n) time, O(1) space. Each column total fits easily in a 64-bit integer, so only the final result needs the modulus.
