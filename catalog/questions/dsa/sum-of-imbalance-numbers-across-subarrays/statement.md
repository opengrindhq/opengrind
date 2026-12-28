Sort a list of numbers and compare each value with the next one. The **imbalance** of the list is how many of those neighbouring pairs are more than 1 apart. Pairs that are equal, or exactly 1 apart, do not count. A list of one number has imbalance 0.

A subarray is an unbroken, non-empty part of an array. Given `nums`, find the imbalance of every subarray, and return the total of those imbalances. Values in `nums` can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= nums.length`
