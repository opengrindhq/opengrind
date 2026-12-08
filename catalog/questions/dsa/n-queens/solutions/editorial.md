## Try every column for every row

Pick a column for each row, in every combination. For nine rows there are nine to the power of nine combinations, about 387 million, and each one needs its own check for attacks. Correct, but far too slow: O(n^n · n²) time, O(n) space.

## Place one queen per row and prune

Place a queen in the top row. For each later row, try the columns in order and skip any that share a column or a diagonal with a queen already placed. Keep three sets: the columns taken, the diagonals taken (row minus column), and the anti-diagonals taken (row plus column). Checking a square is then a set lookup.

When a row has no free square, the placement so far can't be finished. Go back to the row above, remove its queen from the sets, and try its next square.

Walk through six queens. The first queen sits at column 0. Row 1 can't use columns 0 or 1, so it takes column 2. Row 2 takes column 4, and row 3 takes column 1. Row 4 takes column 3. Row 5 has only column 5 left, but that square is on the diagonal from the first queen, so this branch is a dead end. The search undoes row 4 and goes on from there.

The search only visits partial boards that are still safe, so it skips most combinations. It is O(n!) in the worst case, which is still fast for nine rows, and it uses O(n) space for the current placement.
