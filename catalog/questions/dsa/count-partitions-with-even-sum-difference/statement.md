The input is a list of whole numbers, `nums`, with `n` entries.

Picture slicing the array at one of the gaps between neighbouring positions. Gap `i`, for every `i` from `0` up to `n - 2`, leaves a prefix that ends at position `i` and a suffix that starts at position `i + 1`. Neither piece may be empty.

For each gap, take the prefix's total and subtract the suffix's total. Count how many gaps give an even result.

Return that count.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
