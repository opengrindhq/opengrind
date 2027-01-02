## Try both choices at every column

The most valuable coin is tempting, but it can shut out two good ones. In the first example, taking the 6 rules out every other coin. The 4 and the 5 together give 9.

So we need to weigh choices, not grab the largest coin. First, how many choices does one column have? Its two coins touch each other, so it gives at most one.

The picture below uses the fourth example. It picks the top coin of column 1, then the bottom one instead. Watch which cells get shut.

<figure data-figure="same-cells"></figure>

Both coins shut the same cells: the other coin in their column, and every coin in the columns beside it. So swapping a smaller coin for the larger one in its column is always allowed, and never loses anything. Each column now has two choices: leave it empty, or take its larger coin.

Start at the last column and try both. If it stays empty, solve the columns before it. If we take its coin, the column before must be empty, so solve the columns up to two back. Then keep the larger total.

The picture below runs this on the same example. Watch the boxes that share a tint: they ask the same question.

<figure data-figure="choices"></figure>

Nothing is missed, because both choices are tried everywhere. But the same columns are solved again and again. One more column adds nearly two thirds more work, so the time is exponential, at most O(2^n). The calls go `n` deep, which takes O(n) space. At 100,000 columns this never finishes.

## Two running totals across columns

Look at what one box of that tree needed. It needed the best total when its column is empty, and the best when its column has a coin. Work those two out from left to right, and each column is solved only once.

Call them `empty` and `taken`. For each new column:

- **Take its larger coin.** The column before must be empty, so `taken` becomes the old `empty` plus this coin.
- **Leave it empty.** The column before could be either, so `empty` becomes the larger of the two old totals.

The picture below walks the fourth example. Each step fills one column of totals from the column just before it. The blue box is the larger old total, which carries over.

<figure data-figure="walk"></figure>

Solving a problem by building on saved answers to smaller ones is called dynamic programming. Here the smaller problems are the columns so far.

### Why nothing is missed

A new coin can only touch coins in its own column and the one before. So the only thing that matters about the past is whether the column before is empty. We keep the best total for each case. Any smaller total with the same last column could be swapped for it, so forgetting it is safe.

Columns can also stay empty two in a row, as columns 1 and 2 do here. That is why `empty` looks at both old totals. Taking every other column instead gives 12 on this example, not 17.

Both new totals must be worked out from the old pair. If `empty` is overwritten first, `taken` may add a coin that touches the one before it. On `[[1, 2], [3, 4]]` that mistake returns 7 instead of 4.

At the end, return the larger total. The last column may be better left empty, as in the test with coins falling from 8 to 1.

### Cost

Each of the `n` columns takes a few steps, so this is O(n) time. We store only two totals, so it is O(1) space.
