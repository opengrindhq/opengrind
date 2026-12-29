You are given an integer array `nums`. The same number can appear more than once.

A triplet is three indices `i <= j <= k`. An index may be used more than once, so all three can even be equal.

The result of a triplet is `nums[i] ^ nums[j] ^ nums[k]`, where `^` is the bitwise XOR.

<figure data-figure="question"></figure>

Return how many different results the triplets give.

## Constraints

- `1 <= nums.length <= 500`
- `0 <= nums[i] <= 1500`
