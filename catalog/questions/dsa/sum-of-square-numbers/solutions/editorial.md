## Try every pair

We need two squares that add up to `c`, but we don't know either one.

One fact limits the search. No square may be larger than `c`, so neither `a` nor `b` can go past the square root of `c`. For `c = 18` only 0, 1, 2, 3 and 4 fit, because 5² is already 25. A minus sign doesn't change a square, so negative values add nothing new.

The simplest way is to try every `a` with every `b`. The picture below does this for `c = 18`. The grid has a cell for each pair: `a` is the row and `b` is the column. Each step tries one row.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But each total settles only one cell. For `c` near 2 billion, about 46,000 values fit, which makes over 2 billion pairs. That is O(c) time and O(1) space, which is far too slow.

## Walk inward from zero and the root

The values that fit are already in order, and so are their squares. Pair the smallest with the largest: 0² + 4² = 16, which is less than 18.

That one total says more than "this pair is wrong". The 0 was just added to the largest square there is. With any smaller `b` the total is no bigger. So 0 can't be in any answer, and its whole row can go.

The same works the other way. When a total is too big, `b` was just added to the smallest square left. Every larger `a` makes it bigger still, so that `b` can go with its column.

So start `a` at 0 and `b` at the largest value that fits:

1. Work out `a² + b²`.
2. If it equals `c`, return true.
3. If it is too small, move `a` up. If it is too big, move `b` down.
4. If `a` passes `b`, return false.

The picture below runs this for `c = 18`. Watch the grid: each miss crosses out the rest of a row or a column. The dotted cells are repeats, because 3 with 1 is the same pair as 1 with 3.

<figure data-figure="walk-in"></figure>

Moving two positions toward each other like this is called two pointers.

### When the answer is false

A value is dropped only when no partner still left can make `c` with it. So a pair that works is never crossed out, and the walk must reach it. If `a` passes `b` with no match, every pair has been ruled out. The picture below shows this for `c = 11`.

<figure data-figure="no-pair"></figure>

### Easy mistakes

- **Stopping when `a` meets `b`.** The two may be the same number. For `c = 2` the only pair is 1 and 1, so the loop must run while `a <= b`.
- **Moving the wrong one.** For `c = 5` the first total is 0² + 2² = 4, too small. Moving `b` down makes it smaller still, and the pair 1 and 2 is missed.
- **Totals that don't fit.** Near the top of the range a total can pass the largest 32-bit integer. Use a 64-bit type in C++ and Java.

### Cost

Finding the first `b` takes about √c steps. After that each miss moves `a` or `b` by one, and they start about √c apart. That is O(√c) time: under 100,000 steps for the largest `c`. Only `a`, `b` and the total are stored, so it is O(1) space.
