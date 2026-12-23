A row of solid columns stands on flat ground. Column `i` is `height[i]` units tall and one unit wide. Neighbouring columns touch, and a column of height 0 is bare ground.

Rain falls until every place that can hold water is full. Water can't pass through a column or soak into the ground. Nothing stands past the two ends of the row, so water that reaches either end runs off.

<figure data-figure="question"></figure>

Return how much water the row holds, counted in unit squares. Return `0` if it holds none.

## Constraints

- `1 <= height.length <= 2 * 10^4`
- `0 <= height[i] <= 10^5`
