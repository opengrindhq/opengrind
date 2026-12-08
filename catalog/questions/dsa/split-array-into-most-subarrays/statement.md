You get a list of non-negative integers, `nums`. Cut it into one or more pieces. Each piece is a run of neighbouring numbers, and every number belongs to exactly one piece.

A piece scores the bitwise AND of all its numbers. The total score of a cut is the sum of its pieces' scores.

Among the cuts whose total score is as small as possible, return the largest number of pieces any of them has.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
