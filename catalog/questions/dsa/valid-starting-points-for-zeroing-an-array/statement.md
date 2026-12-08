You have a list of whole numbers `nums`, and at least one of them is `0`. Choose a cell that holds a zero as the start, and choose a direction, left or right. A pointer then begins on that cell and repeats these steps until it moves off either end of the list:

- If the cell under the pointer holds `0`, the pointer moves one cell in its current direction.
- Otherwise, the pointer lowers that cell's value by 1, turns around, and moves one cell in the new direction.

A choice of start and direction is valid if, when the pointer leaves the list, every value in `nums` is `0`.

Return how many valid choices there are. A choice is a start cell together with a direction, so the same cell with the other direction counts separately.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 100`
- At least one `nums[i]` is `0`.
