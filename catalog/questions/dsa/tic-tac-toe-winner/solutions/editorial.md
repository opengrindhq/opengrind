## Full game search

You can't tell how good a move is from the board it leaves. It depends on what O does next, and then on what X does after that.

Simple rules fall short. "Win if you can, block if you must, else take a corner" looks only one move ahead. On `["XXO", "O__", "___"]` nobody can win or needs a block, so that rule takes a corner, say the bottom left. O replies at the middle right and has two ways to win, and X can block only one. The centre would have been a win for X.

Some boards are easy, though. When the game is over, the rules give the score: 1 if X won, -1 if O won, 0 for a draw. Every other board gets its score from the boards one move later:

- When X moves, the board is worth the highest of their scores.
- When O moves, it is worth the lowest, because O plays to hurt X.

So score the finished boards first and pass the scores up. The picture below does this for every game that can follow the first example. Watch the two boards where O moves. Under each is a reply that would be better for X, and O never picks it.

<figure data-figure="games"></figure>

X scores -1, 0 and 1 for its three moves, so it takes the last one. A search where one side takes the highest score and the other the lowest is called **minimax**.

### In the code

`value(cells, turn)` returns the score of one board. It checks for a finished line first, then for a full board. Otherwise it plays each empty cell, asks for the score of the new board with the other player to move, and clears the cell again. Then it returns the highest or the lowest of those scores.

The order of the two checks matters. In `["XOX", "XOO", "_XO"]`, X's last move fills the board and also completes a column. That is a win, not a draw.

`best_move` does the same for X's first move, but also remembers where the best score came from.

### Two moves with the same score

The rule asks for the smallest row, then the smallest column. Reading the squares row by row meets them in exactly that order. So keep the first best move, and replace it only when a score is higher, never when it is equal. The picture below shows it on the fourth example.

<figure data-figure="ties"></figure>

Replacing on equal scores keeps the last one instead. On the empty board every first move is a draw, so the answer is row 0, column 0. That version returns row 2, column 2.

### Why it's correct

A finished board's score comes from the rules. On any other board, every legal move is tried, and the player to move takes the one that is best for them. That is what perfect play means. So if the boards below have the right scores, this one does too, all the way up to the first move.

### Cost

From an empty board there are 9 first moves, then 8 replies, then 7, and so on. That is at most 9! = 362,880 orders of play, so the time is O(9!). Games that end early make it less. One board is shared by all the calls, and they go at most 9 deep, so the space is O(9). The board never grows, so both are fixed limits.
