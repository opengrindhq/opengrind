## Check every subarray

A brute-force solution inspects every possible starting index `i` from `0` to `n - 1`. From each start, expand an end pointer `j` as long as `nums[j] == 0`. Each zero element adds 1 to the count. As soon as a non-zero element appears, break out of the inner loop and move to `i + 1`.

When the array contains `100,000` zeros, this checks `100,000 * 100,001 / 2 ≈ 5 * 10^9` pairs: O(n²) time and O(1) space, which times out.

## Running consecutive zero streak

Instead of checking all pairs, observe that a contiguous run of `k` zeros contributes `k * (k + 1) / 2` subarrays.

Rather than waiting for a block of zeros to end, we can count incrementally. When scanning from left to right, each zero extends the current consecutive streak by 1. A zero that extends the streak to length `L` creates exactly `L` new zero-filled subarrays ending at the current index (subarrays of lengths `1, 2, ..., L`).

When a non-zero element is encountered, reset the streak to 0.

Consider `nums = [0, 0, 5, 0]`:

| Index | Value | Streak | Added to total | Running total |
|---|---|---|---|---|
| 0 | 0 | 1 | 1 | 1 |
| 1 | 0 | 2 | 2 | 3 |
| 2 | 5 | 0 | 0 | 3 |
| 3 | 0 | 1 | 1 | 4 |

Because the answer can reach `5,000,050,000`, a 64-bit integer (`long` in Java, `long long` in C++) is required to avoid arithmetic overflow.

This requires a single pass: O(n) time and O(1) space.
