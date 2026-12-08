You get an integer array `nums` and an integer array `pattern`, where every value in `pattern` is -1, 0 or 1. Let `m` be the length of `pattern`.

A subarray of `nums` with `m + 1` elements matches the pattern when each step between neighbouring elements agrees with the matching entry of `pattern`:

- A pattern entry of 1 means the next element is bigger than the one before it.
- A pattern entry of 0 means the next element equals the one before it.
- A pattern entry of -1 means the next element is smaller than the one before it.

Return the number of subarrays of `nums` that match the pattern.

## Constraints

- `2 <= nums.length <= 10^6`
- `1 <= nums[i] <= 10^9`
- `1 <= pattern.length < nums.length`
- `-1 <= pattern[i] <= 1`
