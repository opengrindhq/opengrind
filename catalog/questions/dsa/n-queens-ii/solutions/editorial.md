## Row by row, undoing the last choice

A queen that looks safe now can leave no room for one three rows down. You can't tell by looking at a square whether it leads to a full board.

One thing is certain. There are `n` queens and `n` rows, and two queens can't share a row. So every row holds exactly one queen, and a board is one column chosen for each row.

The simplest way is to build every such board and check it. That is `n^n` boards, about 387 million for nine queens. Most are hopeless early: once the first two queens attack each other, every board that holds them both fails.

So check each queen as it is placed. Fill the rows from the top, and in each row skip the attacked squares. If a row has no safe square, go back up, take the last queen off and try its next safe square.

### Let each row hand back a count

We need only a number, so no board has to be saved. Write one function, `place(row)`. It answers this: with the queens above in place, in how many ways can this row and the rest be filled?

- Past the last row, every queen is placed. That is one board, so return 1.
- Otherwise, try each safe column and add up what the row below returns.

A row with no safe square adds nothing, so it returns 0 without a special case.

The picture below runs this on four queens. Watch the numbers appear in the tree: 0 at a dead end, 1 at a full board, and sums above them.

<figure data-figure="count-up"></figure>

The answer is the top row's count. Making a choice, going deeper and then undoing it is called backtracking.

### Check a square in one step

Comparing a square with every queen above it is slow. Remember instead which lines are taken: one column and two diagonals for each queen.

Each diagonal has a number. On a rising one, the row grows by 1 as the column shrinks by 1, so `row + col` stays the same. On a falling one, both grow together, so `row - col` stays the same. The picture below shows both for one queen.

<figure data-figure="line-numbers"></figure>

Keep three sets: `cols`, `slash` for the rising diagonals and `back` for the falling ones. A square is safe when none of its three numbers is taken. In C++, Java and JavaScript, lists of true and false do the same job. There `row - col` can be negative, so the code adds `n` to make it an index.

When a queen is taken back, its three numbers must come out too. Leave them in and a queen that is gone still blocks squares. On four queens, that mistake returns 0.

### Why each board counts once

A square is skipped only when a queen above attacks it, so no working board is lost. The columns of a board, read from the top, spell the one path that reaches it. So no board is counted twice.

### The doubling shortcut

Every board has a mirror image. So why not count the boards whose first queen is in the left half, and double? The picture below tries it on five queens.

<figure data-figure="half-doubled"></figure>

It returns 8, but the answer is 10. When `n` is odd, the top row has a middle column, and a mirror leaves it where it is. Count the boards that start there once, without doubling, and the shortcut works.

### Cost

No two queens share a column, so the first row has `n` choices, the next at most `n - 1`, and so on. That is at most `n!` full placements, so the time is usually given as O(n!). The diagonals cut far more: for nine queens the search places only 8,393 queens.

The three sets and the calls in progress each hold at most a few entries per row, so the space is O(n).
