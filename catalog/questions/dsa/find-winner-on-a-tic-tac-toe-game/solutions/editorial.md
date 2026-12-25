## Keep a running count for each line

The moves come as a plain list of squares. A win is three marks in a line, and the list never says when a line fills up. The game also stops at the first full line, so we have to notice it on the right move.

We could redraw the board after every move and read all of it. That means eight lines each time: three rows, three columns and two diagonals. But one mark sits on only a few of those lines. Its row and its column always change. The main diagonal, from top left, changes when `row == col`. The anti-diagonal, from top right, changes when `row + col == 2`.

So give each line a single number. An X adds 1 to its lines, and an O takes 1 away. A line at 3 is full of X, and a line at -3 is full of O.

The picture below plays the second example. Watch the count for column 1.

<figure data-figure="line-totals"></figure>

It is correct because each line has three squares, and each adds at most 1. The only way to reach 3 is three X marks. A line that holds both marks can never reach 3 or -3.

Each move changes at most four counts, so it takes O(1) time. Eight counts are stored, whatever the moves are, so the space is O(1).

## Check the lines through each move

The counts work, but they need a rule about signs. We can get the same answer from the board itself, by reading only a few squares.

Before a move, no line is full, or the game would have ended already. A move changes only the lines that hold its square. So if a line is full now, it is one of those lines. Playing the moves out like this is called simulation.

Place the mark. Then check its row, its column, and any diagonal it lies on. If one holds three of the mover's marks, that player wins and we stop.

The picture below plays a game that fills the whole board. The list beside the board spells out all eight lines. Watch how few turn blue on each move, and what happens on the last one.

<figure data-figure="lines-checked"></figure>

### When nobody wins

If the moves run out with no full line, count them. Nine moves fill the board, so the answer is `"Draw"`. Fewer leave an empty square, so it is `"Pending"`. In the first example, six moves are played and no line is full. Three squares are still empty, so the game is pending.

### Two near-misses

Checking only rows and columns misses a win on a diagonal. On `[[0, 0], [0, 1], [1, 1], [0, 2], [2, 2]]`, X holds the main diagonal. That code returns `"Pending"`, but the answer is `"A"`.

Returning `"Draw"` as soon as there are nine moves is wrong too. In the picture above, the ninth move completes a line, so A wins. Look for a win first, and count the moves only after that.

### Cost

Each move checks at most four lines of three squares. That is O(1) time for a move, and there are at most nine moves. The board is always nine squares, so the space is O(1).
