You get a list `nums` of 0s and 1s. Cut it into one or more pieces. Each piece is a run of neighbouring numbers, and together the pieces cover the whole list.

A piece is good when it holds exactly one `1`. The picture shows one way to cut a list into good pieces.

<figure data-figure="question"></figure>

Return the number of ways to cut the list so that every piece is good. Two ways are different when they cut in different places. The number can be large, so return it modulo `10^9 + 7`. If there is no way, return `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- `nums[i]` is `0` or `1`.
