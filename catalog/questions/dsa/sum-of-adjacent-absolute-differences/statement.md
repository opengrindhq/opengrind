You are given a list of integers `nums` and two indices, `lo` and `hi`, where `0 <= lo <= hi < nums.length`.

Return the sum of the absolute differences between neighbouring values from index `lo` to index `hi`, both included. That means adding `|nums[i + 1] - nums[i]|` for every `i` with `lo <= i < hi`. If `lo` equals `hi`, there are no neighbours and the answer is 0.

<figure data-figure="question"></figure>

Aim to solve it with recursion: work out a range's answer from the answers of smaller ranges. The tests check only the returned number, not how you get it.

## Constraints

- `2 <= nums.length <= 100000`
- `-10000 <= nums[i] <= 10000`
- `0 <= lo <= hi < nums.length`
