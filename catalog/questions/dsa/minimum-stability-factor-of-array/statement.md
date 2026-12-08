You are given a list of integers `nums` and a budget `max_c`. You may overwrite up to `max_c` entries with any values you choose. A contiguous slice of the list is called good when the greatest common divisor of its entries is 2 or more. The stability factor is the length of the longest good slice, or 0 when no slice is good.

Return the smallest stability factor you can reach using at most `max_c` overwrites.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= max_c <= nums.length`
