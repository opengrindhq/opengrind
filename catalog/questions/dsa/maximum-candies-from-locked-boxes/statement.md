There are `n` boxes, numbered 0 to `n - 1`. For each box `i` you know:

- `status[i]`: 1 if the box is unlocked, 0 if it is locked.
- `candies[i]`: how many candies are in it.
- `keys[i]`: the numbers of the boxes that the keys inside it open.
- `contained_boxes[i]`: the numbers of the boxes inside it.

You start with the boxes in `initial_boxes`. You can open a box only when you hold it, and it is unlocked or you hold its key.

When you open a box, you take all its candies, its keys and the boxes inside it. A box gives its candies only once. A key can turn up before or after the box it opens, and you keep it.

Return the largest number of candies you can collect.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `status`, `candies`, `keys` and `contained_boxes` each have `n` items.
- `status[i]` is 0 or 1.
- `1 <= candies[i] <= 1000`
- The numbers in `keys[i]` are distinct and between 0 and `n - 1`.
- The numbers in `contained_boxes[i]` are distinct and between 0 and `n - 1`.
- Each box is inside at most one other box.
- `0 <= initial_boxes.length <= n`. It may be empty.
- The numbers in `initial_boxes` are distinct and between 0 and `n - 1`.
