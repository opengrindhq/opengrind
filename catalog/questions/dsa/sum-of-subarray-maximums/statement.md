You are given an array of integers, `nums`. A piece is a run of one or more neighbouring values. Find the largest value in every piece, and return the sum of all those largest values.

<figure data-figure="question"></figure>

Pieces are told apart by position, so two pieces that hold the same values in different places both count.

Values may repeat. They can be negative, so the sum can be too. The sum may not fit in a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
