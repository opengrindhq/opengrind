## Flip from each zero

One zero is easy: count the 1s in its row and its column. Two zeros can reach the same 1, and that 1 must count once.

The simplest way is to do what the question says. For each 0, walk along its row and down its column, flip every 1, and count it.

The order matters. If we flip while still looking for zeros, a flipped cell looks like an original 0. It would then flip more cells. On `example-1` that mistake flips all 8 ones, but the answer is 4. So we list every 0 first, and only then flip.

A flipped cell holds 0, so the next walk passes over it. That stops double counting. The flips go into a copy, `after`, so the input stays as it was.

The picture below runs this on the fourth example, one step for each 0. Watch the last step: that walk flips nothing.

<figure data-figure="each-zero"></figure>

This is correct, but it repeats work. A matrix of side `n` can hold close to `n²` zeros, and each one walks `2n` cells. That is O(n³) time. The copy and the list of zeros take O(n²) space.

## Mark zero lines, then count

The last walk found nothing because its row and its column had already been walked, each for another 0. A second 0 in a line adds nothing to that line.

So turn the question around. Instead of asking what each 0 flips, ask each 1 whether it flips. **A 1 flips exactly when its row or its column holds a 0.** How many zeros the line holds makes no difference.

That answer is a yes or no for each row and each column. Keep them in two lists, `zero_row` and `zero_col`, all false at first. One pass over the matrix fills them: a 0 at row `i`, column `j` sets `zero_row[i]` and `zero_col[j]` to true.

The picture below runs that pass on the same example, one row at a time. Watch column 1 in the second step: it is set to true again, and nothing changes.

<figure data-figure="mark"></figure>

A second pass visits each cell. If it holds 1, and its row or its column is true, add one to the total.

The picture below runs the second pass. Look at the first cell. Its row and its column are both true, and the total still goes up by one.

<figure data-figure="count"></figure>

### Why it's correct

A 0 can flip a 1 only if they share a row or a column. So a 1 with no 0 in either line is never reached. A 1 with a 0 in either line is always reached. The second pass visits each cell once, so no 1 is counted twice.

The matrix is never changed, so a flipped cell can't be taken for an original 0.

### Where it goes wrong

It is tempting to add up the 1s in every row with a 0, then the 1s in every column with a 0. A 1 on two such lines is added twice. On `double-count-trap`, the matrix `[[1, 0], [0, 1]]`, that returns 4 instead of 2. Use one "or" for each cell, not two sums.

The two passes can't be merged into one either. A 0 further down a column is not seen yet when the cells above it are read. On `zero-bottom-right`, a single merged pass returns 0 instead of 6.

### Cost

Each pass visits all `n²` cells and does constant work on each, so this is O(n²) time. Any method must read every cell, so it can't be faster. The two lists hold `n` values each, which is O(n) space.
