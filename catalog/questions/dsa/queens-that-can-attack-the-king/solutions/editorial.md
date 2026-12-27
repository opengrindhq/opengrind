## Walk out from the king in eight directions

It is easy to see that a queen lines up with the king. The hard part is that another queen may stand between them.

### The tempting check

Take each queen and count how many rows and how many columns it is from the king. Zero rows means the same row. Zero columns means the same column. Equal counts mean the same diagonal.

So we could report every queen that passes. The picture below does that on the second example. Watch the last queen: it is on a diagonal, but it can't attack.

<figure data-figure="lines-up"></figure>

### Brute force

We can repair that check. For each queen that lines up, look through all the other queens for one that stands in between. Report the queen only if there is none.

This is correct, but it compares queens with each other. With `q` queens, that is up to about `q × q` comparisons, or O(q²). On a full board, up to 27 queens line up with the king. Checking each against the other 62 takes up to about 1,700 comparisons. The test for "in between" is also easy to get wrong.

### Start from the king instead

**In each direction from the king, only the first queen can attack, because it blocks every queen behind it.** So we never compare two queens. We walk from the king, one square at a time, and stop at the first queen or at the edge.

To ask quickly whether a square holds a queen, we first put all the queens' squares in a set. A set answers "is this in here?" in constant time on average.

A direction is a pair `(dx, dy)`, the change in row and in column for one square. Each is -1, 0 or 1. That gives nine pairs. One of them, `(0, 0)`, doesn't move, so we skip it. The other eight are the row, the column and both diagonals, each walked both ways.

The picture below walks the same example. Watch the walk down and left: it stops at once, and the queen behind is never looked at.

<figure data-figure="walks"></figure>

This is a simulation: the code does what your finger would do on a real board.

### Why it is correct

A queen that attacks shares one of those eight lines with the king, and nothing stands between them. So it is the first queen on that walk, and we report it. Any other queen in that direction has the first one in its way. A queen on no line is never met.

### Slips to avoid

**Walking on after a queen.** Without the `break`, the walk reports the blocked queens too. On `row-block`, four queens stand in the king's row, and that code returns all four instead of one.

**Losing a diagonal.** If `dx` and `dy` always change together, only one of the two diagonals is walked. On `far-anti-diagonal`, the only queen is on the other one, and that code returns nothing.

### Cost

Building the set takes O(q) time. The eight walks together visit at most 27 squares on this board, however many queens there are. So the time is O(q) and the walk itself is O(1). The set holds every queen, so the space is O(q).
