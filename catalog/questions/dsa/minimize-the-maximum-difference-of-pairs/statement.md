You are given a list of integers `nums` and an integer `p`. Choose `p` pairs of positions in the list, so that no position belongs to more than one pair. The gap of a pair is the absolute difference between its two values.

Make the choice so that the widest gap among the chosen pairs is as small as possible, and return that widest gap. When `p` is 0 there are no pairs, and the widest gap of no pairs is taken to be 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= p <= nums.length / 2`
