A flowerbed is a row of plots. In the list `flowerbed`, a `1` is a plot with a flower and a `0` is an empty plot. No two flowers stand in plots next to each other.

You want to plant `n` new flowers in empty plots, so that still no two flowers are next to each other. The flowers already there stay where they are. The first and last plots have a neighbour on one side only.

<figure data-figure="question"></figure>

Return `true` if all `n` new flowers fit, and `false` if they don't.

## Constraints

- `1 <= flowerbed.length <= 20000`
- Each `flowerbed[i]` is `0` or `1`.
- No two flowers in `flowerbed` are next to each other.
- `0 <= n <= flowerbed.length`
