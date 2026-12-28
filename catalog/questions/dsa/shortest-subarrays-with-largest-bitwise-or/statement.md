You are given an array `nums` of `n` non-negative integers, indexed from 0.

A run is one or more elements next to each other. Its value is the bitwise OR of its elements: a bit is 1 when at least one element has a 1 there.

For each index `i`, look only at the runs that start at `i`. Find the largest value any of them has, then the length of the shortest run with that value.

<figure data-figure="question"></figure>

Return an array `answer` of length `n`, where `answer[i]` is that length for index `i`.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
