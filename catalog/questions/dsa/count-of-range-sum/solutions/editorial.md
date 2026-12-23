## Check every pair of running totals

A list of 100,000 numbers has about five billion stretches. Even adding each one up in a single step takes too long.

First, make a total cheap. Keep a list `prefix` of running totals: `prefix[k]` is the sum of the first `k` numbers, and `prefix[0]` is 0. The stretch from position `i` up to, but not including, position `j` totals `prefix[j] - prefix[i]`. So each stretch is one pair of running totals, an earlier one and a later one.

The picture below checks every pair of the first example.

<figure data-figure="every-range"></figure>

This is correct, because no pair is skipped. But there are about n²/2 pairs, so it takes O(n²) time. The running totals take O(n) space. We need one look-up to settle many pairs at once.

## Split the running totals and count across the middle

Fix a later total, say 4, with a range of 3 to 5. The earlier total must be 3 to 5 less than it, so from -1 to 1. That range of allowed earlier totals is the **window** of 4.

If the earlier totals were sorted, the window's totals would sit side by side. We would only need the two ends. But sorting the whole list loses which total came first.

So split the running totals in half. Every total in the left half comes before every total in the right half, however each half is ordered inside. So count the pairs across the middle, and only then sort the two halves into one. The pairs inside a half are counted the same way, by splitting that half again.

Watch the triangle in the picture below fill up, one block for each merge.

<figure data-figure="merges"></figure>

Two places are split apart exactly once, so each pair is counted at one merge and never again. This is merge sort with a count added before each merge.

### Counting the pairs across the middle

Take one merge, with both halves sorted. For each right total `right`, the window runs from `right - upper` to `right - lower`. `first` is the first left total that is not below the window. `past` is the first one above it. The totals from `first` up to `past` count, and there are `past - first` of them.

In the last three steps of the picture below, all six totals are in play. Watch the window move right as the right total grows.

<figure data-figure="windows"></figure>

Sorting a half moves its totals to new places. So a cell in the triangle stands for two totals as they lie now, not for the stretch that had those places at the start. Each pair is still counted exactly once.

### Why it is correct

The left half is sorted, so everything before `first` is too small and everything from `past` on is too big. The count for one right total is exact.

Three slips break this:

- **Leaving out the top end.** On `nums = [2, 3]` with a range of 2 to 5, the whole list totals exactly 5. It counts, so the answer is 3, not 2.
- **Assuming the running totals only grow.** A negative number brings them down. On `[0, -2, 2]` with a range of -1 to 1, the last total is back at 0. That is why the halves need sorting.
- **Adding in 32 bits.** One number can nearly fill 32 bits, so a sum of a few can overflow. Use a 64-bit type for the running totals.

### Cost

Halving gives about log₂ n levels. As the right total grows, `first` and `past` only move forward. So at each level they pass over the left halves once, and the merges pass over the list once. That is O(n log n) time. The running totals and the merged copy take O(n) space.

The Python version finds `first` and `past` with two binary searches in place of two moving positions. That adds a factor of log n to the counting on paper, but Python's built-in search is fast enough for 100,000 numbers.
