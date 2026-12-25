## One walk for each direction

It's tempting to count every pawn in the rook's row and column. But a piece in between stops the rook, so some of those pawns are out of reach. The hard part is telling them apart.

### Brute force

Check each pawn on its own. Is it in the rook's row or column? If so, look at every square between the two. The rook can capture the pawn only if all of them are empty.

This is correct, but it reads the same squares again and again. On a board with R rows and C columns, about R + C pawns can share the rook's row or column. Each check can read a whole row or column.

### Start from the rook instead

**In each direction, only the first piece matters, because the rook can't pass it.** So we don't need to visit the pawns at all. We find the rook and walk one direction at a time, square by square:

- An empty square: keep walking.
- A pawn: count it and stop.
- A bishop: stop without counting.
- The edge of the board: stop.

The picture below walks the second example. Watch the grey squares on the left: they hold a pawn, and the walk never reads it.

<figure data-figure="walks"></figure>

The code keeps each direction as a pair `(dr, dc)`, the change in row and column for one square. Then one loop serves all four directions.

### Why it is correct

The rook's move goes in one of the four directions, and we walk them all. In each one, every square before the first piece is empty, so the rook can reach that piece. If it is a pawn, it counts. Nothing behind it can be reached, so stopping misses no capture. The four directions share no square, so no pawn is counted twice.

### Two slips to avoid

**Forgetting what stands between.** On `pawn-behind-pawn`, two pawns stand side by side to the right of the rook. Counting the row gives 2, but only the first can be captured.

<figure data-figure="every-pawn"></figure>

**Counting a bishop.** A bishop stops the walk just as a pawn does, but it is not a capture. On `adjacent-bishop`, code that adds one for any first piece answers 1, not 0.

<figure data-figure="any-piece"></figure>

### Cost

Finding the rook reads up to R × C squares. The four walks together read less than one row and one column: at most 14 squares on this board. So the time is O(R × C), all of it spent finding the rook.

The brute force has to find the rook too, so on an 8 by 8 board the saving is small. The larger gain is simpler code, with one rule for each kind of square. We keep only a few numbers, so the space is O(1).
