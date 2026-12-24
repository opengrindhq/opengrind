A board is a square grid with `n` rows and `n` columns. Its squares are numbered from 1 to n² in a zig-zag. Square 1 is at the bottom left. The bottom row runs left to right, the row above it runs right to left, and so on, changing direction with every row.

You are given `board`, with the top row first. A cell holds `-1`, or it starts a snake or a ladder and holds the number of the square you are sent to.

<figure data-figure="question"></figure>

You start on square 1. On each turn you roll a six-sided die:

- You move to a square 1 to 6 squares ahead. You can't go past square n².
- If that square starts a snake or a ladder, you must take it.
- You take at most one snake or ladder per roll. If it leaves you on a square that starts another one, you stay there.

Return the fewest rolls needed to reach square n², or `-1` if it can't be reached.

## Constraints

- `2 <= n <= 20`
- `board` has `n` rows of `n` cells.
- Each cell is `-1` or a square number from 1 to n².
- Square 1 and square n² never start a snake or a ladder.
