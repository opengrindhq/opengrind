The board is 12 columns wide. You are given at most 40 rows, and the space above them is empty, as tall as the piece needs. Row 0 is the bottom row. Each row is a list of 12 cells, where `1` means filled and `0` means empty. No row of the board is full yet.

You get one Tetris piece, given as a letter. Each piece is four cells. Here are the shapes, with the top row first and `#` for a cell:

- `I`: `####`
- `O`: `##` over `##`
- `T`: `.#.` over `###`
- `L`: `..#` over `###`
- `J`: `#..` over `###`
- `S`: `.##` over `##.`
- `Z`: `##.` over `.##`

The piece may be turned to any of its distinct orientations: 0, 90, 180 or 270 degrees. It may not be flipped. Then pick a left column for it, so that it fits within the 12 columns. The piece falls straight down until one more step would overlap a filled cell or the floor. Its cells stay where they land. Any row that is now full is cleared.

Return the largest number of rows that one piece can clear, over all turns and left columns.

## Constraints

- `0 <= len(board) <= 40`
- every row has exactly 12 cells, each `0` or `1`
- no row of `board` is already full
- `piece` is one of `I`, `O`, `T`, `L`, `J`, `S`, `Z`
