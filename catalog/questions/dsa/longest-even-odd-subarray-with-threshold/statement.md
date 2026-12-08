You are given a list of whole numbers `nums` and a cap `threshold`. Look for the longest stretch of neighbouring positions, from `l` to `r`, that meets three rules:

- The number at `l` is even.
- Each pair of neighbours in the stretch differs in parity: one is even and the other is odd.
- Every number in the stretch is at most `threshold`.

Return the number of positions in the longest such stretch. Return `0` if no stretch meets the rules.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= threshold <= 100`
