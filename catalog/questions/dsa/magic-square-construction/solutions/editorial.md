## Search every filling

Each number touches a row, a column and sometimes a diagonal. Fixing one line can break two others.

One thing is known before we start: the total. The numbers 1 to `n * n` add to `n * n * (n * n + 1) / 2`, shared equally by `n` rows. So every line must add to `n * (n * n + 1) / 2`. For `n = 3` that is 15.

So we can search. Fill the cells from the top left, trying each unused number in order. When a finished line misses the total, back up and try the next number. This is called backtracking.

The picture below runs it for `n = 2`, where every line must add to 5. Watch the cell under the first number.

<figure data-figure="search"></figure>

Every start fails, so the answer for `n = 2` is an empty array. For `n = 3` the same search succeeds. The eighth first row it tries can be finished.

It is correct, because it gives up on a filling only when a line is already wrong. But a 5 by 5 grid has 25! fillings, a number with 26 digits. The time is O((n²)!) in the worst case, and the space is O(n²). We need a rule that places every number without guessing.

## Build by cases on n

No single simple rule fits every size. Three rules cover them all, and the remainder of `n` divided by 4 picks the rule.

### Odd sizes: a staircase

Write 1 in the middle of the top row. For each next number, go one cell up and one right. Leaving one edge comes back on the opposite edge. If that cell is filled, go one cell down instead. This is the Siamese method.

In the picture below, watch the tints. They change each time the walk drops down.

<figure data-figure="staircase"></figure>

The walk fills the grid in groups of `n` numbers. Each group visits every row once and every column once, because each step moves to a new row and a new column. The next picture tints the finished square to show why the sums agree.

<figure data-figure="why-lines-agree"></figure>

Every row and column takes one number from each group, and one from each place inside a group. So they all add to the same total. On a diagonal, numbers that face each other across the centre add to `n * n + 1`, and the centre is half of that.

Starting in the top left corner keeps the rows and columns right but breaks the diagonals. `example-1` catches it: they add to 12 and 24, not 15.

### Sizes divisible by 4: flip half the cells

Write the numbers in order. Then flip some: replace `x` with `n * n + 1 - x`. In each group of four neighbours in a row, the outer two add to the same as the inner two. So flip one pair and keep the other.

The picture below flips one row at a time.

<figure data-figure="flip"></figure>

A larger size repeats this 4 by 4 pattern in both directions. No number is used twice. A flipped number takes the value of the cell facing it across the centre, and that cell is flipped too.

### Other even sizes: four odd squares

For `n = 2` return an empty array, as the search showed.

For 6, 10, 14 and so on, let `m = n / 2`, which is odd. Build one `m` by `m` staircase square and use it four times, with a different amount added to each quarter.

<figure data-figure="four-blocks"></figure>

The columns are right and the rows are not. So swap cells up and down between blocks: each column keeps its sum while the rows level out. The picture below does this for `n = 6`.

<figure data-figure="swap"></figure>

For a larger size, let `k = (n - 2) / 4`. Swap `k` cells on the left of each top row with the cells `m` rows below. Swap the last `k - 1` columns the same way. In the middle row of the block, the left swaps start one column later. This is the Strachey method.

The middle row is the trap. Without the shift, every row and column is still right. But on `six-by-six` the diagonals add to 84 and 138, not 111.

### Cost

Each case writes every cell a constant number of times, so the time is O(n²). The grid itself takes O(n²) space. The answer has `n * n` numbers, so no method can be faster.
