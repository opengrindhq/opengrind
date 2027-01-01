You are given an array `nums` that holds only the values 0, 1 and 2.

A subsequence keeps some of the values, in their original order, and may skip any others. It is special when it is made of one or more 0s, then one or more 1s, then one or more 2s, and nothing else.

Return the number of special subsequences of `nums`. Two subsequences are different when they use different sets of positions, even if they spell the same values. Return 0 when there are none. The number can get huge, so return it modulo `10^9 + 7`.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 2`
