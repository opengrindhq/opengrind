## Try every start

A list of n values has about n²/2 runs of neighbours, and any of them might count. We need the total without multiplying out each one.

The plain way takes each value as a start and multiplies its way right. Every value is at least 1, so the product never gets smaller as the run grows. Once it reaches `k`, every longer run from that start is too big as well, and we can stop.

The picture below walks the last example. The grid has a cell for every run: its row is the start, its column the end. Each step settles one row, and the answer is the number of blue cells.

<figure data-figure="every-start"></figure>

No start is skipped, so the count is right. But stopping early only helps when the products grow fast. With 30,000 ones and a large `k`, no walk ever stops, and that is about 450 million runs. The time is O(n²). We keep only a product and a count, so the space is O(1).

The lower rows show the waste: later walks multiply the same neighbours again.

## Slide a window across the list

When a walk from one start gets too big, the next start holds the same values without the first. We already know their product. Divide out the first value, and there is no need to start again.

So keep one run, from `left` to `right`, and its product. This run is called a window. Take in one value on the right. While the product is at least `k`, divide out the value at `left` and move `left` one place right.

That leaves the longest run ending at `right` whose product is below `k`. Any later start inside the window gives a shorter run, which only leaves values out, so it counts too. So the number of runs that end at `right` and count is the number of starts in the window: `right - left + 1`.

The picture below runs this on the same list. This time each step settles a column: every run that ends at `right`. Watch the green cells, and check that there is one for each box in the window.

<figure data-figure="window"></figure>

The cells that count are the same eleven as before. This technique is called a sliding window.

### Why nothing is missed

`left` passes a start only when the run from there to `right` has a product of at least `k`. Adding more values can't make it smaller. So that start is finished for every later `right` too, and `left` never has to go back.

Every run ends at exactly one place. We count it when `right` is there, so each run that fits is counted once.

### The traps

**Counting a product equal to `k`.** The limit is strict, so the window must shrink while the product is at least `k`, not only while it is above. The second example starts with a value equal to `k`. The picture below shows the window going empty, with `left` one place past `right`. The width is then 0, so nothing is added.

<figure data-figure="equal-to-k"></figure>

**Adding one for each `right`.** The last step above adds two runs: the pair of ones, and the last one alone. Adding only one there gives 2, but the answer is 3.

**Forgetting a tiny `k`.** An empty window has a product of 1. If `k` is 0 or 1, that is still not below `k`, so the loop would keep dropping values past `right`. No product is ever below 1, so return 0 before starting.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each value enters the window once and leaves at most once. That is at most `2n` moves, so the time is O(n). We store two positions, a product and a count, so the space is O(1).
