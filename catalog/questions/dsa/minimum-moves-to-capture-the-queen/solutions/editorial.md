## Check for a clear line, otherwise answer two

This looks like a search. Two pieces can move, each move changes what the other can reach, and we want the fewest moves.

A search does work. Start from the given board, try every rook move and every bishop move, and repeat from each new board until one move captures the queen. Exploring round by round like this is called breadth-first search. The first round already has up to 27 boards, and each of those has its own moves.

Before writing that, ask how large the answer can get.

### Two moves are always enough

Say the rook is in neither the queen's row nor her column. Then it can reach her in two ways: up or down first, or sideways first. The picture below shows both on the fourth example. Watch what happens when the bishop gets in the way.

<figure data-figure="two-routes"></figure>

The other case is a rook that is already in the queen's row or column. If nothing is between them, one move captures her. If the bishop is between them, move the bishop first.

<figure data-figure="step-aside"></figure>

The bishop can always take that step. The squares beside the line hold no piece, because all three pieces are on the line.

**So the answer is 1 or 2, and there is nothing to search for. We only check whether one move is enough.**

### Is one move enough?

A piece captures in one move when two things hold. It is on a line it can move along to the queen, and the other white piece is not between them. That gives three lines to check:

- **Row:** the rook and the queen have the same row, `a == e`.
- **Column:** they have the same column, `b == f`.
- **Diagonal:** the bishop is as many rows away from the queen as columns.

The picture below checks all three on the first example.

<figure data-figure="clear-line"></figure>

For the row and column, the bishop is in the way when it is on the same line and its position is between the other two. The diagonal needs the same two checks for the rook. Its row must be between the bishop's and the queen's. It must also be on that diagonal, so the line from the bishop to the rook has the same slope as the line from the bishop to the queen.

The code compares the two slopes by multiplying: `(a - c) * (f - d) == (b - d) * (e - c)`. A slope is rows divided by columns, and multiplying avoids dividing by zero. On the fourth example, the rook is in the way:

<figure data-figure="line-blocked"></figure>

### Two slips to avoid

**Forgetting the other piece.** Checking only that the pieces line up gives 1 on `rook-blocked-by-bishop`. The bishop is between them there, so the answer is 2.

**Seeing a blocker that isn't one.** On `bishop-behind-rook`, all three pieces are in one row, but the bishop is on the far side of the rook. It blocks nothing, and the answer is 1. So check that the piece is between the two, not only on the line.

### Cost

There are three lines to check, each with a few comparisons. That is O(1) time and O(1) space.
