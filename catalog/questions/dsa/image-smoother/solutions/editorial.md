# Image Smoother

Each output pixel is the rounded-down average of a small block of input pixels. The block is the pixel and its up-to-eight neighbours. Only cells inside the grid count, so the divisor changes at the edges. Write every result into a new grid, so that no pixel is smoothed from a value that has already changed.

## Look through the whole grid for each pixel

For each output pixel, go through every input pixel and keep the ones within one row and one column of it. Average those. This is correct, because it uses exactly the cells in the block.

It is also slow. With m rows and n columns, each of the m times n outputs scans all m times n inputs, so the time is O(m^2 n^2). At 200 by 200 that is far too much work. The extra space is the output grid.

## Visit the nine cells around each pixel (optimal)

For each output pixel, visit the nine offsets from minus one to one in each direction. Skip any offset that falls outside the grid. Add the cells that remain, count them, and write the rounded-down average.

Each output does a fixed nine checks, so the time is O(m times n). The output grid is the only large memory, so the space is O(m times n).

## Walk through

Take the grid 0, 0, 0 over 0, 9, 0 over 0, 0, 0. The centre pixel sees all nine cells, and 9 divided by 9 is 1. An edge pixel sees six cells, so 9 divided by 6 is 1. A corner sees four cells, and 9 divided by 4, rounded down, is 2. The answer is 2, 1, 2 over 1, 1, 1 over 2, 1, 2.
