You are given a list `nums` of positive integers.

A piece is one or more numbers that sit next to each other in the list. The bitwise AND of a piece is taken bit by bit: a bit is 1 only when every number in the piece has a 1 there. The AND of a single number is that number.

<figure data-figure="question"></figure>

Find the largest AND that any piece gives. Return the length of the longest piece that gives it.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
