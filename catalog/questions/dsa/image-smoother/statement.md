You are given a grid img of whole numbers that holds the brightness of each pixel in a grayscale image.

Build a new grid of the same size. Each new pixel is the average brightness of the old pixel and every existing pixel that touches it, including pixels that touch diagonally. A pixel can have up to eight touching neighbours. Pixels outside the grid do not exist, so a pixel on an edge or in a corner averages fewer values. Round each average down to a whole number.

Return the new grid.

## Constraints

- 1 <= m, n <= 200, where m is the number of rows and n is the number of columns
- 0 <= img[i][j] <= 255
