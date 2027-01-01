You are given an array `nums` of positive integers, indexed from 0.

In one move, pick two neighbours where the left one is at most the right one: `nums[i] <= nums[i + 1]`. Add `nums[i]` into `nums[i + 1]`, then remove `nums[i]` from the array.

<figure data-figure="question"></figure>

Make as many moves as you like, in any order, or none. Return the largest value that can be left in the array at the end.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
