Tower `i` in a row holds `heights[i]` bricks. You may take bricks off any towers, but you may never add any. After that, the row must form a mountain. Pick one tower as the peak. Going from the first tower up to the peak, the heights never drop. Going from the peak to the last tower, the heights never rise.

Return the largest total number of bricks the row can keep.

## Constraints

- `1 <= heights.length <= 10^3`
- `1 <= heights[i] <= 10^9`
