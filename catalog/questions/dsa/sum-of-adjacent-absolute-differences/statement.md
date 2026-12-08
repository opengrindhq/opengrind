You are given a list of integers `nums` and two indices, `lo` and `hi`, where `0 <= lo <= hi < nums.length`.

Find the sum of the absolute differences between neighbouring values from index `lo` to index `hi`. That means adding `|nums[i + 1] - nums[i]|` for every `i` with `lo <= i < hi`. If `lo` equals `hi`, there are no neighbours and the answer is 0.

Aim to compute the sum recursively: split the index range into two smaller ranges, solve each one the same way, and combine the results. The tests check only the returned number, not how you get it.

## Constraints

- `2 <= nums.length <= 100000`
- `-10000 <= nums[i] <= 10000`
- `0 <= lo <= hi < nums.length`
