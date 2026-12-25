You are given a grid `img` of whole numbers. Each number is the brightness of one pixel in a grayscale image.

Build a new grid of the same size. Each new value is the average brightness of the pixel in that place and all the pixels that touch it, including diagonally, as they were in `img`. Round the average down to a whole number.

A pixel can touch up to eight others. One on an edge or in a corner touches fewer, so its average is over fewer values. Nothing outside the grid counts.

<figure data-figure="question"></figure>

Return the new grid.

## Constraints

- `1 <= m, n <= 200`, where `m` is the number of rows and `n` is the number of columns
- `0 <= img[i][j] <= 255`
