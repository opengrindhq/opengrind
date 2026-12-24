## Scan the whole board after each move

The referee sees one mark at a time, but a win is a whole line. After each move we must know whether some line has just filled up.

The simplest way is to keep the board and look at all of it. After each move, read every row, every column and both diagonals. If one of them holds only one player's marks, that player has won. Skip lines that start with an empty cell, or an empty line would look like a win.

The picture below runs this on a game that player 1 wins on a diagonal. Watch the list of lines: it shows how many hold the new mark, in green.

<figure data-figure="every-line"></figure>

This is correct, because every line is checked. But an `n` by `n` board has `2n + 2` lines of `n` cells, so each move costs O(n²) time. A full game has up to n² moves. At `n = 100` that is about 200 million cells read. The board itself takes O(n²) space.

Most of that reading is wasted. In the picture, a move changes two, three or four lines, and the others are read again anyway.

## Count each player's marks per line

A move can only complete a line that runs through its own cell. Every other line is just as it was, and it wasn't a win a move ago.

So which lines run through a cell? Always its row and its column. The main diagonal, from top left to bottom right, holds the cells where `row == col`. The anti-diagonal, from top right to bottom left, holds the cells where `row + col == n - 1`. That is at most four lines.

We don't need to read those lines either. For each player and each line, keep a tally: how many cells of the line that player holds. A move adds 1 to the mover's tallies for its lines. When one of them reaches `n`, the player holds the whole line.

The picture below plays the same game. Watch the tally for the main diagonal: it goes up on three of the moves, and the third one wins.

<figure data-figure="tallies"></figure>

### Why it's correct

No cell is marked twice, so each mark adds 1 to a tally exactly once. A tally of `n` therefore means `n` different cells of that line, which is all of them. A line can only become full on a move that adds to it, and we check every tally that move changed. So no win is missed, and none is reported early.

Two traps break a near-miss:

- **Skipping the diagonals.** In the game above, player 1 never fills a row or a column. Code that checks only those two returns 0 on the winning move.
- **One tally for both players.** On a 2 by 2 board, player 1 marks `(0, 0)` and player 2 marks `(0, 1)`. A shared tally for row 0 reaches 2 and reports a win, but nobody holds that row.

### Cost

Each move updates and checks at most four numbers, so it takes O(1) time whatever the board's size. Each player has `n` row tallies, `n` column tallies and two for the diagonals. That is `4n + 4` numbers in all, or O(n) space. The board itself is never stored.
