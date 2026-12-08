You have two black-and-white pictures, `img1` and `img2`. Each is a square grid of `n` rows and `n` columns. A `1` is a black cell and a `0` is a white cell.

You may slide every black cell of `img1` together by the same amount, any number of steps up, down, left or right, and then lay the picture over `img2`. Black cells that slide past the edge of the grid disappear. The pictures cannot be turned.

The overlap for a slide is the number of cells that are black in both pictures once the slide is done. Return the largest overlap you can get with any slide, including no slide at all.

## Constraints

- `1 <= n <= 30`
- `img1` and `img2` are both `n` by `n`
- Every cell is `0` or `1`
