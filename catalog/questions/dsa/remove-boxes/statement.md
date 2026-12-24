You have a row of boxes. Each box has a colour, given as a positive integer. Colours can repeat.

In one round you remove a block: one or more touching boxes that all share a colour. It can be part of a longer run of that colour. Removing `k` boxes scores `k × k` points. The boxes left then slide together, so boxes that were apart can touch.

Keep going until no box is left. Return the highest total score you can reach.

<figure data-figure="question"></figure>

## Constraints

- `1 <= boxes.length <= 100`
- `1 <= boxes[i] <= 100`
