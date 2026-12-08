You are given an array `height` of non-negative integers that describes a row of solid columns standing side by side, drawn like a bar chart. Column `i` is `height[i]` units tall and exactly one unit wide, and neighbouring columns touch, with no gaps between them. A column of height 0 is bare ground.

Rain falls on the row until every place that can hold water is full. Water settles in the low parts of the row, but nothing holds it in beyond the two ends: any water that can flow past the first or the last column runs off and is lost. Water can't pass through a column or soak into the ground.

Return the total amount of water held in the row after the rain, measured in unit squares (one unit wide by one unit tall). Return `0` if the row holds no water.

## Constraints

- `1 <= height.length <= 2 * 10^4`
- `0 <= height[i] <= 10^5`
