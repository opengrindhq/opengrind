## Try every last two picks

Most numbers could follow many different chains. Whether one may follow depends on a gap chosen earlier.

How much of the chain do we have to remember? Only its last two picks. They fix the last gap, and that gap is all the next pick must respect.

So keep the longest chain for every pair of positions `(i, j)`, where `i` and `j` hold the last two picks. Look at each earlier position `k`. If the gap from `k` to `i` is at least the gap from `i` to `j`, the chain ending with `(k, i)` can take `j`. Add 1 to its length.

The picture below runs this on `nums = [8, 7, 10, 8]`. Watch the pair 7, 10: the 8 before it is refused, because the gap would grow from 1 to 3.

<figure data-figure="last-pairs"></figure>

Every chain has some last pair, and every pair is tried, so nothing is missed. But each pair looks at every earlier position. That is O(n³) time and O(n²) space, which is too slow for 10,000 numbers.

## Keep the best chain for each last value and gap

Two things are wasted. Positions that hold the same value are treated as different, though only the value decides the next gap. And each pair searches again for a chain that can take its gap.

Values only go up to 300, so gaps only go up to 299. That leaves few questions to ask: **how long can a chain ending on `v` be, and still take a next gap of `g`?** If we keep that answer for every `v` and `g`, adding a number `w` after `v` is one lookup. Read row `v` under the gap between them, and add 1.

A chain that ends with a gap of 2 can take a next gap of 2, 1 or 0. So its length counts for gap 2 and every smaller gap. A number on its own has no last gap, so it counts for every gap.

The picture below runs the same four numbers. Watch 10 being added after 7. Row 7 holds a chain of 2, but not under gap 3.

<figure data-figure="next-gap"></figure>

Keeping answers to small questions and building larger ones from them is called dynamic programming.

### Why it's correct

What may follow a chain depends only on its last value and its last gap. So among chains that end on `v` and can take a gap of `g`, the longest is always the best to extend. Every valid chain is built one pick at a time, and each of its picks reads a box that is at least as long as the chain so far.

Two details matter:

- **Equal gaps are allowed.** A chain that ends with gap `g` must count under `g` itself, not only below it. On `[1, 4, 7, 10, 13]` every gap is 3 and the answer is 5. Code that wants a strictly smaller gap returns 3.
- **A row is filled after all the reading.** When `w` appeared before, its own row is one of those read. So the code collects the new lengths in `exact` first, then fills row `w`, keeping the larger number in each box.

### Cost

Let `V` be the largest value, at most 300. Each number reads one box for every earlier value and then fills one row. Both take about `V` steps, so the time is O(n · V), about 3 million reads for 10,000 numbers. There are `V` rows of `V` boxes, so the space is O(V²), however long the list is.
