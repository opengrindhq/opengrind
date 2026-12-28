You get a list of non-negative integers, `nums`. Cut it into one or more pieces. Each piece is a run of neighbouring numbers, and every number belongs to exactly one piece.

A piece scores the bitwise AND of all its numbers. A piece with one number scores that number. The total of a cut is the sum of its pieces' scores.

<figure data-figure="question"></figure>

Find the smallest total any cut can reach. Of the cuts that reach it, return the number of pieces in the one with the most pieces.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
