You are given an array `nums` of length `n`. You start at index 0 and must reach index `n - 1`.

From index `i` you may jump to any later index `j`. The jump scores `(j - i) * nums[i]`, where `nums[i]` is the value at the index you jump from. Your total score is the sum of the scores of all your jumps.

Return the largest total score you can get by the time you reach index `n - 1`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
