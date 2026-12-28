A garden has one apple tree at every point `(i, j)` where `i` and `j` are integers. It has no end in any direction. The tree at `(i, j)` has `|i| + |j|` apples, where `|x|` is the absolute value of `x`.

You buy a square plot centered at `(0, 0)`, with its sides parallel to the axes. Its side length is a positive whole number. You get the apples of every tree inside the plot or on its border.

<figure data-figure="question"></figure>

Given `needed_apples`, return the smallest perimeter of a plot that holds at least `needed_apples` apples. The perimeter is four times the side length.

## Constraints

- `1 <= needed_apples <= 10^15`
