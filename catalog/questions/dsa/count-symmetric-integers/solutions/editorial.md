## Check each integer

We test every integer in the range `[low, high]` against the symmetry rules.

For each number:
1. Determine its number of digits. If the count of digits is odd, it cannot be symmetric, so skip it.
2. If the count of digits is even, let this length be `2k`.
3. Compute the sum of the first `k` digits and the sum of the remaining `k` digits.
4. If the two sums are equal, increment our count of symmetric integers.

Because `high <= 10000`, any integer in range has at most 5 digits. The only even lengths that can appear are 2-digit numbers (`k = 1`) and 4-digit numbers (`k = 2`). Single-digit numbers, 3-digit numbers, and the 5-digit number 10000 are all odd length and immediately discarded.

### Walkthrough on `low = 10, high = 30`

Every integer in `[10, 30]` has length 2 (`k = 1`). The first half is the tens digit and the second half is the units digit. The condition requires `tens = units`.

| Integer | Tens digit | Units digit | Equal? | Running count |
|---|---|---|---|---|
| 10 | 1 | 0 | No | 0 |
| 11 | 1 | 1 | Yes | 1 |
| 12..21 | - | - | No | 1 |
| 22 | 2 | 2 | Yes | 2 |
| 23..30 | - | - | No | 2 |

The total count of symmetric integers in `[10, 30]` is 2.

### Complexity

- **Time:** `O((high - low) * d)`, where `d <= 5` is the maximum number of digits. Across at most `10^4` numbers, this requires fewer than `5 * 10^4` digit operations.
- **Space:** `O(d) = O(1)` to store the digits of each tested number.
