## Try every limit from zero

You may change a few entries, but which ones? Trying every choice doubles the work with each entry, so that is hopeless.

First, what should a changed entry become? Only 1 divides 1. So an entry set to 1 breaks every good slice that holds it, and no other value does better.

Now turn the question round. Name a limit, and ask how many changes keep every good slice within it. A slice longer than the limit contains a window exactly one longer. So it is enough to break every good window of length limit + 1.

One change can break several windows, because windows overlap. The picture below shows which entry to pick.

<figure data-figure="best-entry"></figure>

So walk from the left. When a good window holds no change yet, change its last entry. Taking the choice that is best right now, and never going back, is called a greedy scan.

The picture below checks limits 0, 1 and 2 this way. Watch how one red entry pays for several windows.

<figure data-figure="scan-limits"></figure>

### Why the count is the fewest

The first unbroken window needs a change somewhere inside it. Every later window that holds any of its entries also holds its last one. So moving that change to the last entry never loses a window.

### Cost

There are up to `n` limits, each with up to `n` windows of up to `n` numbers. Each GCD takes up to log M steps, where M is the largest value. That is O(n³ log M) time and O(1) space. With 100,000 equal numbers and no changes allowed, the walk tries every limit, and that is far too slow.

## Binary search on the limit

Two things are slow: trying every limit, and reading whole windows.

Start with the limits. If some changes keep every good slice within 3, they also keep it within 4. So a bigger limit never needs more changes, and one check settles a whole side.

Keep `lo` and `hi` around the answer and check the middle limit, `mid`. If it fits the budget, `hi` moves onto `mid`, which may be the answer. If not, `lo` moves to `mid + 1`. Halving a range of answers like this is called binary search on the answer.

<figure data-figure="halve-limits"></figure>

With so few limits, that saves nothing yet. But each check halves what is left, so for 100,000 numbers 17 checks are enough.

Next, the windows. Store the GCD of every block of 1, 2, 4, 8 and so on neighbours, before any check. Each block is two stored blocks of half its length.

<figure data-figure="stored-gcds"></figure>

This grid is called a sparse table. Now take the longest stored length that fits in a window. One such block from the front and one from the back always cover it. They may overlap, and that is fine: a GCD doesn't change when a number is counted twice.

<figure data-figure="two-blocks"></figure>

### Three traps

- **Paying for each window.** On `shared-change-trap`, `[2, 2, 2]` with one change, both pairs share the middle 2. Counting them apart returns 2, but the answer is 1.
- **Changing the first entry.** On `double-trap`, `[6, 6, 6, 6]` with one change, it leaves the next window whole. That returns 3, but the answer is 2.
- **Forgetting limit 0.** On `change-all-to-zero`, the budget covers every entry, so no good slice is left. Starting `lo` at 1 returns 1.

### Cost

The table holds about n log n GCDs. Each of the log n checks looks at up to `n` windows, with one GCD for each. A GCD takes up to log M steps, so the total is O(n log n log M) time. The table takes O(n log n) space.
