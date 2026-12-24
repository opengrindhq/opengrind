## Replay every legal game

The board shows where the marks are, but not the order they were placed in. We must decide whether any order makes a legal game.

The simplest way is to play every game. Start from the empty board. If X and O have the same number of marks, X moves next, and otherwise O does. Try that mark in every empty square, and keep each new board to look at later. When a player has a line, that game is over and no board follows. If the target board ever turns up, the answer is `true`.

The picture below runs this on the fourth example. Watch the board that turns red: X has just filled a diagonal, so that game stops and the search goes back to another one.

<figure data-figure="replay"></figure>

This is correct, because a board is valid exactly when some legal game reaches it. A set of boards already seen keeps us from playing on from the same board twice.

It is also far more work than we need. Legal games reach 5,478 different boards. When the answer is `false`, the search takes all of them before it can say so. With R boards, that is O(R) time and O(R) space on each call.

## Check the counts and the winners

Two rules of the game settle the question without replaying it.

The first is that the players take turns. The picture below counts the marks after each move of a full game. When X has just moved, X is one ahead. When O has just moved, the counts are equal. Any other pair of counts is impossible.

<figure data-figure="turns"></figure>

The second is that the game stops when somebody fills a line. So the player with a line placed the last mark, and that fixes the counts exactly:

- If X has a line, X just moved, so X must be one ahead.
- If O has a line, O just moved, so the counts must be equal.
- Both players can't have a line. The game would have stopped at the first one.

So count the marks, then read the eight lines: three rows, three columns and two diagonals. The picture below does this on a board with three marks each. Watch the four cases at the bottom: a line for X rules out two of them at once.

<figure data-figure="check-lines"></figure>

Counting alone would accept this board. It takes the line and the counts together to refuse it.

### One player, two lines

It is tempting to refuse a board where X has two lines, since the game stops at the first. But two lines can share a square, and one mark there finishes both. The picture below shows such a board, and its answer is `true`.

<figure data-figure="two-lines"></figure>

So the code asks whether each player has a line, never how many.

### Why it's correct

We have shown that a legal board must pass every check. A board that passes can also be reached. If nobody has a line, place its marks in turn, in any order: no line can appear on the way.

If one player has a line, the counts say that player moved last. That player has at most five marks, so any two of their lines share a square. Place a mark that sits on all their lines at the very end. Until then nobody has a line, so the game runs to exactly this board.

### Cost

The code reads nine squares and eight lines of three, whatever the board holds. That is O(1) time and O(1) space.
