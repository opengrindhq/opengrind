## Place coins one at a time

Each row is one coin longer than the last. So `n` doesn't tell us directly how many rows it completes.

The simplest way is to lay the coins and see. Remember how many places the current row has, and how many of them are filled. When the row is full, count it and start a longer one.

The picture below does this for the third example, `n = 7`. Watch for the rows that turn green.

<figure data-figure="coin-by-coin"></figure>

It is correct, because it does exactly what the question says. But `n` can be about two billion, and every coin takes a step. That is O(n) time and O(1) space, which is too slow.

## Peel off whole rows

We never needed to place each coin. Row 5 takes 5 coins, so if the pile has at least 5, the row will be complete. One comparison and one subtraction settle the whole row.

So check whether the pile covers the next row. If it does, take that row off and count it. If not, stop. The picture below runs this on the second example, `n = 14`.

<figure data-figure="peel"></figure>

**The trap is the comparison.** A row that takes the very last coins is still complete. So the test must be "at least as many", not "more than". With `n = 3`, a strict test stops after one row, but the answer is 2.

Each step completes one row, so the cost depends on the number of rows. Rows get longer as we go, so there are only about √(2n) of them. That is O(√n) time and O(1) space. Even the largest `n` completes only 65,535 rows, so this is fast enough to pass.

## Search the row count

Peeling still visits every row. To skip rows, we need to know what `k` rows cost in all, without adding them up one by one. The picture below finds a formula for that.

<figure data-figure="two-stairs"></figure>

So `k` rows need `k × (k + 1) ÷ 2` coins. Now we can test any count of rows in one step: does that total fit in `n`?

One test tells us about many counts:

- **It fits.** This count is possible, so no smaller count can be the largest.
- **It doesn't fit.** More rows need even more coins, so no larger count fits either.

So try the middle count, and either way about half of the counts are out. Keep `low` and `high`, the smallest and largest counts still possible. When they meet, that count is the answer. This is called binary search on the answer.

The picture below runs it on `n = 7` again. Watch what each try crosses out.

<figure data-figure="halve-counts"></figure>

### Why nothing is missed

A count is crossed out for one of two reasons. Either it needs too many coins, or a larger count is known to fit. The answer is the largest count that fits, so neither reason can remove it.

### Three traps

**Rounding the middle down.** When a count fits, `low` moves onto it. Say `low` is 1 and `high` is 2. Rounded down, the middle is 1 again, so nothing changes and the loop never ends. Rounding up always tries something new. The test `two-coins-trap` catches this.

**Overflow.** The first middle can be 50,000, and 50,000 × 50,001 doesn't fit in a 32-bit integer. So the C++ and Java code use 64-bit integers.

**Trusting the square root alone.** The number of rows is close to √(2n), but rounding that down is often one too high. For 2 coins it gives 2, and the answer is 1.

### Cost

Each try removes about half of the counts. That is O(log n) time, and only a few numbers are stored, so O(1) space.

The code starts `high` at 100,000 when `n` is larger, since the answer never passes 65,535. So it needs at most 17 tries. On 7 coins the search is no faster than peeling: each takes 3 steps. For the largest `n`, peeling takes 65,535 steps and the search at most 17.
