You get a grayscale picture as a grid `image` with `m` rows and `n` columns. Each pixel holds an intensity from `0` to `255`. You also get a whole number `threshold`.

Two pixels are neighbours when they share an edge. A patch is any 3 x 3 square of pixels in the picture. A patch is smooth when every pair of neighbours inside it differs by at most `threshold`.

<figure data-figure="question"></figure>

The level of a smooth patch is the sum of its nine intensities divided by 9, rounded down.

A pixel can be in several smooth patches. Its result is the average of their levels, rounded down. A pixel in no smooth patch keeps its own intensity.

Return the results as a grid of the same size as `image`.

## Constraints

- `3 <= m, n <= 500`
- `0 <= image[i][j] <= 255`
- `0 <= threshold <= 255`
