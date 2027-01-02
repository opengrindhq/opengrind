## Build every array

Each index can end on only three values: `-a[i]`, 0 or `a[i]`. What's hard is that the value you pick now decides what fits next.

The simplest way is to build every possible `B`. Check whether it rises, count its moves, and keep the smallest count.

The picture below does this for the second example, `a = [4, 9]`. Each column is one finished array. Watch how few of them survive.

<figure data-figure="every-array"></figure>

Nothing is skipped, so the answer is right. But two values already make 9 arrays, and every extra index makes three times as many. Checking one array reads all `n` values. That is O(3ⁿ · n) time, and O(n) space for the array being built. Twenty values would need over 3 billion arrays.

## Track three values per index

We need to choose as we go, without listing every array. The tempting rule is to take the cheapest value that still rises. The picture below tries it on the fourth example, `a = [5, 2, 1, 3]`.

<figure data-figure="stuck"></figure>

Staying at 0 was free, but it forced the next value up to 2, and then nothing fitted. Paying one move for -5 would have left room. At the time, we can't tell which choice will be needed.

So don't choose yet. What comes next depends only on the value just before it, and there are only three of those. For each one, remember the fewest moves that end there. Nothing else about the past matters.

Take a value `v` at index `i`. Look at the values before it that are lower than `v`, and take the smallest count among them. Add 1 if `v` is a move, or 0 if the index stays at 0. If nothing before is lower, `v` can't be reached.

The picture below fills the cells one at a time. Orange marks the cheapest value that may come before. Blue marks any other that may.

<figure data-figure="keep-all"></figure>

The answer is the smallest count in the last column. Keeping the best count for each ending, and building each from the ones before, is called dynamic programming.

### Why nothing is missed

Any rising array that ends on `v` has some lower value just before it. We try all of them. Two arrays that end on the same value leave the same room for the rest, so only the cheaper one is worth keeping.

If a whole column can't be reached, the answer is -1. On `a = [1, 1, 1, 1]` only three different values exist, so four of them can't rise. Writing `<=` in place of `<` breaks on exactly this test: it returns 0.

### Cost

Each index compares three values with at most three before it. That is constant work, so the time is O(n). Only the last column is kept, so the space is O(1).

### What the answer looks like

There is a pattern in the results. A rising array can hold 0 only once, so at least `n - 1` indices must move.

And one index can always stay. If a rising array has no 0, put 0 in place of its last negative value, or of its first value if none is negative. It still rises, with one move fewer. So the answer is always `n - 1` or -1.

That gives a second O(n) solution. Look for an index where the values of `a` before it strictly fall and those after it strictly rise.
