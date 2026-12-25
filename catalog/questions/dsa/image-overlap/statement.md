You have two black-and-white pictures, `img1` and `img2`. Each is a grid of `n` rows and `n` columns. A `1` is a black cell and a `0` is a white cell.

You may slide `img1` over `img2`: all its cells move together, any number of steps up, down, left or right. Cells that slide past the edge are lost. The picture can't be turned or flipped.

The overlap of a slide is the number of cells that are then black in both pictures. Return the largest overlap any slide can give. Not moving at all is also a slide.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 30`
- `img1` and `img2` are both `n` by `n`
- Every cell is `0` or `1`
