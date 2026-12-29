You are given an array `nums` that holds only 0s and 1s.

In one move, you choose an index `i` and flip every value from index `i` to the end of the array. Flipping turns a `0` into `1` and a `1` into `0`. The values before index `i` stay as they are. You may make as many moves as you like.

Return the fewest moves that make every value in `nums` equal to `1`. If every value is already `1`, the answer is `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 1`
