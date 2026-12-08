You are given a string `boxes` made of `0` and `1`. A `1` means that box holds one ball, and a `0` means the box is empty. Box `i` and box `i + 1` are next to each other.

In one operation, you move one ball from its box to a neighbouring box. Several balls may end up in the same box.

For each box, find the fewest operations needed to gather all the balls into that box. Each answer is worked out from the starting state of the boxes.

Return a list with one answer per box, in order.

## Constraints

- The length of `boxes` is between 1 and 2000.
- Each character of `boxes` is `0` or `1`.
