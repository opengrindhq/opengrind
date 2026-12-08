You have a row of boxes. Each box has a colour, given as a positive whole number.

In one round you choose a block of touching boxes that all share the same colour. A block can be a single box, and it can be just part of a longer run of that colour. Remove the block and score the square of its length: a block of 3 scores 9, and a block of 1 scores 1. The boxes left behind slide together, so boxes that were apart can now touch.

Keep removing blocks until no box is left. Return the highest total score you can reach.

## Constraints

- `1 <= boxes.length <= 100`
- `1 <= boxes[i] <= 100`
