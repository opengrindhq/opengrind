In an infinite garden, there is an apple tree at every point with whole-number coordinates. The tree at `(i, j)` has `|i| + |j|` apples, where `|x|` is the absolute value of `x`.

You buy a square plot of land. The plot is axis-aligned and centered at `(0, 0)`, and its side length is a positive whole number. A tree's apples count when the tree is inside the plot or on its border.

Given `needed_apples`, return the smallest perimeter of a plot that holds at least `needed_apples` apples. The perimeter is four times the side length.

## Constraints

- `1 <= needed_apples <= 10^15`
