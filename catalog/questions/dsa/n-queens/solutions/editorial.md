## Try every column for every row

A queen that looks safe now can leave no room for one three rows down. So we can't tell which first square is right by looking at it.

One thing is certain. There are `n` queens and `n` rows, and two queens can't share a row. So every row holds exactly one queen, and a board is a choice of one column for each row.

The simplest way is to build every such board and check it. Two queens clash when they share a column, or when they are as many columns apart as they are rows apart. That second case is a diagonal.

The picture below runs this on three queens, the second example. Watch which rows clash. In four of the six boards, the first two queens already attack each other.

<figure data-figure="full-boards"></figure>

It is correct, because no choice of columns is skipped. But each of `n` rows has `n` choices, so there are `n^n` boards. For nine queens that is about 387 million. Each needs up to `n²` pair checks, so the time is O(n^n · n²). The space is O(n), not counting the boards returned.

## Place one queen per row and prune

If two queens clash, every board that holds them both is wrong. So check each queen as it is placed, and never build the boards below a clash.

Fill the rows from the top. In each row, try the columns from left to right and skip any attacked square. The picture below runs this on four queens. Watch for a row with every square crossed out. That is a dead end, and the search goes back up to move a queen.

<figure data-figure="row-by-row"></figure>

The search placed 16 queens to find both boards. Trying every column in every row means 256 boards to check for the same answer.

This is called backtracking: make a choice, go deeper, then undo the choice and try the next one. Dropping a branch that can't work is called pruning.

### Check a square in one step

Comparing a square with every queen above it is slow. Instead, remember which lines are taken. A queen blocks one column and two diagonals, and each of those lines has a number.

Going down a falling diagonal, the row and the column both grow by 1, so `row - column` stays the same. On a rising diagonal, one grows as the other shrinks, so `row + column` stays the same. The picture below shows both numbers for one queen.

<figure data-figure="line-numbers"></figure>

Keep three sets: columns, falling diagonals and rising diagonals. A square is safe when none of its three numbers is in its set. In C++, Java and JavaScript, three lists of true and false do the same job. There `row - column` can be negative, so the code adds `n - 1` to make it an index.

The sets are shared by the whole search. When a queen is taken back, its three numbers must come out too. Otherwise a queen that is gone still blocks squares, and boards go missing.

### Why nothing is missed

A square is skipped only when a queen above attacks it, and no working board has such a pair. Every safe square is tried. So each working board is reached, and by one path only, because its columns spell out that path.

Two shortcuts break this. Stopping at the first board returns one board for four queens, which have two. Checking only the row just above is worse, as the picture below shows.

<figure data-figure="row-above-only"></figure>

### Cost

No two queens share a column, so the first row has `n` choices, the next at most `n - 1`, and so on. That is at most `n!` full placements, so the time is usually given as O(n!). The diagonals cut far more. For nine queens the search places about 8,400 queens, not 387 million boards.

The current columns, the three sets and the calls in progress each hold at most a few entries per row. So the space is O(n), not counting the boards returned.
