## Halve the range

Keep two positions, `low` and `high`, that bracket the places the target could still be. Look at the middle position.

- If its value is the target, return its position.
- If its value is smaller than the target, the list is sorted, so every position up to the middle is smaller too. Move `low` past the middle.
- If its value is larger, move `high` before the middle.

Each look throws away half of what is left, so the range shrinks to nothing after about log2(n) looks. When `low` passes `high`, the target is not there, so return `-1`.

Take `nums = [2, 4, 6, 8, 10, 12, 14]` and target `10`. The range is positions 0 to 6. The middle is position 3 (value 8), which is too small, so `low` becomes 4. The new middle is position 5 (value 12), which is too big, so `high` becomes 4. The last middle is position 4 (value 10). That matches, so the answer is 4.

Time is O(log n) and space is O(1). A front-to-back scan also finds the answer, but it can take n steps, which breaks the rule for this problem.
