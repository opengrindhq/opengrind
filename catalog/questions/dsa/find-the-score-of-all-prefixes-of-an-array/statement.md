For an array `arr`, its conversion array holds, at each position `i`, the value `arr[i]` plus the largest value among `arr[0]` through `arr[i]`. The score of an array is the sum of its conversion array.

Given `nums`, return a list `ans` where `ans[i]` holds the score of the first `i + 1` values of `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
