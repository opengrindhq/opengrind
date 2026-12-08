You are given a list `nums` of non-negative whole numbers. Cut it into three pieces, left, middle and right. Each piece is a non-empty run of neighbouring numbers, the left piece comes first, and together the pieces cover the whole list.

A cut is good when the sum of the left piece is at most the sum of the middle piece, and the sum of the middle piece is at most the sum of the right piece.

Two cuts are different when the left piece or the middle piece ends at a different position. Return how many good cuts there are. The count can be large, so return it modulo 10^9 + 7.

## Constraints

- `3 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
