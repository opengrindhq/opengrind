You get a list of integers, `nums`, and a window size, `k`.

Look for two windows of length `k` that sit side by side. The first window starts at some index `a`, and the second starts right after it, at index `a + k`. Both windows must be strictly increasing, meaning each number is larger than the one before it. Equal neighbours do not count as increasing.

Return true if two such windows exist, and false otherwise.

## Constraints

- `2 <= nums.length <= 100`
- `1 < 2 * k <= nums.length`
- `-1000 <= nums[i] <= 1000`
