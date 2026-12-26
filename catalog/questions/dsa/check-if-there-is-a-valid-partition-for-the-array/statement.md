You are given an array of positive integers, `nums`. Cut it into one or more contiguous pieces, so that every value belongs to exactly one piece.

A piece is good when it is one of these:

- a pair: two equal values, such as `[4, 4]`;
- an equal triple: three equal values, such as `[9, 9, 9]`;
- a rising triple: three values that go up by exactly one each step, such as `[3, 4, 5]`. `[1, 3, 5]` goes up by two, so it is not good.

<figure data-figure="question"></figure>

Return `true` if some way of cutting the array uses only good pieces. Otherwise return `false`.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
