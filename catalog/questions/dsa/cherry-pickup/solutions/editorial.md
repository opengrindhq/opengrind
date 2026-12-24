## Try every outbound trip

A cherry taken on the way out is gone on the way back. So the best way back depends on which way out we took.

The simplest way is to try them all. Fix one trip out, pick its cherries, and empty those cells. The way back is then one trip over what is left. Its best total comes from a small table: each cell adds its cherry to the better of the cells above and to the left.

The picture below runs this on a three by three field with one thorn. Watch the right-hand field: it shows what each trip out leaves behind.

<figure data-figure="every-trip"></figure>

It is correct, because every trip out is tried with its best way back. But a trip out on an `n` by `n` field is `2n - 2` moves, and any `n - 1` of them can be the downs. For `n = 50` that is about 10²⁸ trips. Each one also fills a table, so the time is O(C(2n - 2, n - 1) · n²), with O(n²) space.

## Step both trips together

A tempting shortcut keeps only the best trip out. The picture below tries it on a field of four rows.

<figure data-figure="best-first"></figure>

So the two trips must be chosen together. That is awkward while one comes after the other. The way out of it is to walk the way back from its other end.

<figure data-figure="turn-round"></figure>

Now the question is about two walkers who leave the top-left together, one move at a time. After `t` moves, a walker in row `r` is in column `t - r`. So two rows are enough to say where both of them are.

How they got to those rows doesn't matter for what comes next. A cherry already taken lies fewer moves from the start, so neither walker can reach it again. For each pair of rows, only the best total so far can win.

Each walker came from the row above or from the same row. So a pair comes from at most four pairs one move ago. Take the best of those, then add the cherries under the walkers. Building answers for small states from earlier ones is called dynamic programming.

The picture below fills one small table for each move. Watch the tinted pairs one move ago: the new total comes from the best of them.

<figure data-figure="pair-rows"></figure>

Swapping the two walkers changes nothing, so the code only fills pairs where walker one's row is not below walker two's.

### Three traps

When the rows are equal, both walkers stand on one cell, and its cherry counts once. On `[[1, -1, 1], [1, 1, 0], [0, 1, 1]]`, counting it twice returns 9, but the answer is 5.

The start is a shared cell too. On `[[1]]` the answer is 1.

A pair nobody can reach needs a value far below any real total, the -∞ in the picture. A 0 there would look like a real total. On the third example, `[[0, -1], [-1, 1]]`, that mistake returns 1 for a trip that can't be walked. If the last pair is never reached, return 0.

### Cost

There are `2n - 2` moves and at most `n²` pairs after each one. A pair looks at four others, so the time is O(n³): under 250,000 pairs for `n = 50`. Only the tables for this move and the last one are kept, so the space is O(n²).
