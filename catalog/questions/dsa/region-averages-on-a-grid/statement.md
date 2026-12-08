You get a grayscale picture as a grid `image` with `m` rows and `n` columns. Each pixel holds an intensity from `0` to `255`. You also get a whole number `threshold`.

Two pixels are neighbours when they share an edge.

A patch is any 3 x 3 square of pixels in which every pair of neighbouring pixels differs in intensity by at most `threshold`. A pixel can belong to several patches.

The level of a patch is the sum of its nine intensities divided by 9, rounded down. The result for a pixel is the average of the levels of the patches that contain it, rounded down. A pixel that belongs to no patch keeps its own intensity.

Return the result as a grid of the same size as `image`.

## Constraints

- `3 <= m, n <= 500`
- `0 <= image[i][j] <= 255`
- `0 <= threshold <= 255`
