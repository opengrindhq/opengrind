Think of `nums` as a landscape. For each position `i`, look left and right for the nearest value that differs from `nums[i]`, skipping over equal copies.

- Position `i` is part of a hill when both of those nearest different values are smaller than `nums[i]`.
- Position `i` is part of a valley when both of them are larger than `nums[i]`.
- Neighbouring positions with equal values form one group, and a group counts once, not once per position.
- A position with no different value on its left, or none on its right, is neither a hill nor a valley.

Return the number of hills and valleys.

## Constraints

- `3 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
