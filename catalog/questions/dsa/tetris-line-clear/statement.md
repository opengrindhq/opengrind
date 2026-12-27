You have a board 12 columns wide and one Tetris piece. Drop the piece once so that it clears as many rows as possible, and return that number.

`board` is a list of rows, and row 0 is the bottom row. Each row has 12 cells: `1` is filled and `0` is empty. The space above the given rows is empty, as tall as the piece needs. No row is full yet.

<figure data-figure="question"></figure>

`piece` is a letter. Each piece has four cells. Here are the shapes, top row first, with `#` for a cell:

- `I`: `####`
- `O`: `##` over `##`
- `T`: `.#.` over `###`
- `L`: `..#` over `###`
- `J`: `#..` over `###`
- `S`: `.##` over `##.`
- `Z`: `##.` over `.##`

A drop goes like this:

- Turn the piece by 0, 90, 180 or 270 degrees. You may not flip it over.
- Pick its left column, so that the whole piece is inside the 12 columns.
- It falls straight down until one more step would hit a filled cell or the floor. It can't slide sideways on the way.
- Every row that is now full is cleared.

Return the largest number of rows one drop can clear, or 0 if no drop clears any.

## Constraints

- `0 <= len(board) <= 40`
- every row has exactly 12 cells, each `0` or `1`
- no row of `board` is full
- `piece` is one of `I`, `O`, `T`, `L`, `J`, `S`, `Z`
