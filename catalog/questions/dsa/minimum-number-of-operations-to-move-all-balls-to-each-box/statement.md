You are given a string `boxes` made of `0` and `1`. Box `i` holds one ball if `boxes[i]` is `1`, and is empty if it is `0`.

In one operation, you move one ball to the box right before or right after the one it is in. A box can hold any number of balls.

<figure data-figure="question"></figure>

For each box, find the fewest operations needed to gather all the balls into that box. Each answer starts again from the boxes as given.

Return a list with one answer per box, in order.

## Constraints

- `1 <= boxes.length <= 2000`
- Each character of `boxes` is `0` or `1`.
