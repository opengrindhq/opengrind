## Add each layer's share to every cell

The rule is easy to state for four big quarters. The hard part is that it holds again inside every quarter, at every size. One cell sits in many squares at once.

So take one size of square at a time. Cut the whole grid into quarters first. For `n = 2`, a quarter holds 4 values, so the quarters start at 0, 4, 8 and 12. Add the right amount to every cell.

Then cut each 2 by 2 square the same way. Its quarters are single cells, so the amounts are 0, 1, 2 and 3. A bigger grid only needs more passes.

The picture below runs this on the first example, one row at a time. Watch the rows come round a second time.

<figure data-figure="layers"></figure>

This is correct, because later amounts can't undo an earlier order. The first pass puts the quarters 4 apart. Everything added later comes to at most 3, so no cell can cross into the next quarter's values. The same holds at every size.

### Cost

There are `n` passes, and each one visits all `4^n` cells. That is O(n · 4^n) time. For `n = 2` it makes 32 updates to fill 16 cells. Beyond the returned grid, it uses O(1) space.

## Fill quarters with value blocks

The passes come back to every cell, because no cell knows its final value until the last pass. But look at one quarter on its own. It follows the same rule as the whole grid. Only its first value differs.

So a square can be filled from three facts: where it is, how wide it is, and its first value. Call them the corner `(r, c)`, the side `span`, and `base`.

Each quarter holds `block = half × half` values. Give the quarters their first values in the order of the rule:

- top-right: `base`
- bottom-right: `base + block`
- bottom-left: `base + 2 × block`
- top-left: `base + 3 × block`

Then fill each quarter the same way. A square of one cell has nothing to cut, so write `base` there and stop.

The picture below runs this on the first example. Each step cuts one square. Watch the small grid: it holds the first value each quarter is given.

<figure data-figure="quarters"></figure>

Cutting a problem into smaller copies of itself and solving each one is called divide and conquer.

### Why it's correct

The four blocks sit one after another, with no gap and no overlap. So every value in one quarter is smaller than every value in the next, whatever happens inside. Inside, the same argument holds again, down to single cells. Each value from `base` on goes to exactly one cell.

The slip to watch for is losing `base`. Code that starts every square at 0 again still gets `n = 1` right. On the first example it fills all four quarters with 0 to 3.

### Cost

Each cell is written once. The calls that only cut squares add about a third more: 21 calls fill the 16 cells of the first example. So the time is O(4^n), which is the size of the answer. No method can do better, since every cell must be written.

The returned grid takes O(4^n) space. The recursion is only `n + 1` calls deep.
