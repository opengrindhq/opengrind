You are given a crossword board, an `m` by `n` grid called `board`. Each cell is one of these:

- a space `" "`: an open cell
- a lowercase letter: a cell already filled in
- `#`: a blocked cell

You are also given a `word`. Return `true` if the word can be placed on the board, and `false` if it can't.

The word goes in one straight line, across a row or down a column. It may be written in either direction. A placement is allowed when:

- No cell it covers is blocked.
- Each cell it covers is open, or already holds the letter the word puts there.
- The cell just before the word and the cell just after it, along the same line, are each blocked or off the board. They can't be open or hold a letter.

The picture shows the fourth example, where the answer is `true`.

<figure data-figure="question"></figure>

## Constraints

- `m == board.length` and `n == board[i].length`, with `1 <= m * n <= 2 * 10^5`
- Each cell of `board` is a space, `#`, or a lowercase English letter
- `1 <= word.length <= max(m, n)`
- `word` contains only lowercase English letters
