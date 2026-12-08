There are `n` boxes, labelled from 0 to `n - 1`. Box `i` is open when `status[i]` is 1, and locked when it is 0. Each box holds three things:

- `candies[i]` candies.
- `keys[i]`, the labels of the boxes whose keys are inside box `i`.
- `contained_boxes[i]`, the labels of the boxes found inside box `i`.

You start with the boxes listed in `initial_boxes`. You can open a box you hold when it is open, or when you hold its key. Opening a box takes its candies, its keys and the boxes inside it. Each box opens at most once. A box you never hold can't be opened, and a box inside another box is only found once that other box has been opened.

Return the most candies you can collect.

## Constraints

- `n == status.length == candies.length == keys.length == contained_boxes.length`
- `1 <= n <= 1000`
- `status[i]` is 0 or 1.
- `1 <= candies[i] <= 1000`
- The labels in `keys[i]` are distinct and between 0 and `n - 1`.
- The labels in `contained_boxes[i]` are distinct and between 0 and `n - 1`.
- Each box is inside at most one other box.
- `0 <= initial_boxes.length <= n`
- Each label in `initial_boxes` is between 0 and `n - 1`.
