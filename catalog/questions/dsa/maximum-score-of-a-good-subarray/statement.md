You get a list of positive whole numbers `nums`, indexed from 0, and an index `k`.

A window is a run of neighbouring positions from index `i` to index `j`, where `i <= j`. Its score is its smallest value times its length: `min(nums[i..j]) * (j - i + 1)`.

A window is good when it covers position `k`, meaning `i <= k <= j`. Return the largest score that a good window can have.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 2 * 10^4`
- `0 <= k < nums.length`
