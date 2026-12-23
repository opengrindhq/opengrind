There are `n` buildings in a row, numbered from 0 on the left. Building `i` is `heights[i]` metres tall. The ocean is to the right of the last building.

A building has an ocean view if every building to its right is strictly shorter than it. A building of the same height blocks the view. The last building always has a view.

Return the positions of the buildings that have an ocean view, in increasing order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= heights.length <= 10^5`
- `1 <= heights[i] <= 10^9`
