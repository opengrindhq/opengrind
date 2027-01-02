You have a list of whole numbers `nums`, and at least one of them is `0`. Choose a cell that holds `0` as the start, and choose a direction, left or right. A pointer begins on that cell and repeats these steps until it moves off either end of the list:

- If the cell under the pointer holds `0`, the pointer moves one cell in its current direction.
- Otherwise, the pointer lowers that cell by 1, turns around, and moves one cell in the new direction.

A choice is valid if every value in the list is `0` when the pointer leaves it. Each choice starts from the original `nums`.

Return how many valid choices there are. The same start with the other direction is a separate choice.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 100`
- At least one `nums[i]` is `0`.
