## Try every pick

Each position offers two values, and a choice that looks fine now can block the next one. We don't know which values to take, or where the best run starts.

The simplest way is to build every possible array. Each position has two choices, so `n` positions give 2 × 2 × ... × 2 arrays. For each one, walk along it and measure its longest run that never goes down.

The picture below does this on the third example. Each step tints one value in every column, and fills in the array those values make, with its longest run.

<figure data-figure="every-choice"></figure>

It is correct, because no array is skipped. But each extra position doubles the work. That is O(2ⁿ × n) time and O(n) space. Even 30 positions make over a billion arrays.

## Best run ending with each choice

Many of those arrays have runs that end on the same value. The next value is only compared with the value just before it, so how the run began makes no difference.

The picture below takes three runs that end on a 6, then adds a 7. Watch which of them still matters.

<figure data-figure="same-end"></figure>

So for each value, one length is enough: the longest run that ends on it. Each position has two values, so that is two lengths per position.

To find the length for a new value, look at the two values just before it:

- If a value before is not larger, its run can grow by one.
- If both can, follow the longer run.
- If neither can, a new run of length 1 starts here.

The picture below walks the fourth example. The upper grid holds the values, and the lower one holds the lengths. A blue value can lead into the new one, and a crossed-out one is too big. Watch index 3, where the run moves from `nums1` to `nums2`.

<figure data-figure="walk"></figure>

Building each answer from the answers just before it is called dynamic programming. Here the grid has two rows, and each column needs only the one before.

### Why nothing is missed

Every run ends on some value, and we find the longest run for every value. That run either starts there or continues from one of the two values before it, and we check both. The answer is the largest length found anywhere, not the one at the end. In the fourth example the best run stops at index 3.

It is tempting to keep a single run and always take the smaller value that fits. On `nums1 = [2, 1, 1, 1]` and `nums2 = [2, 2, 1, 1]`, that keeps the run 2, 2 and then gets stuck. The best run starts one place later: 1, 1, 1, with length 3. Keeping two lengths holds both runs until one wins.

Two smaller mistakes are common. Equal values may follow each other, so compare with `<=`, not `<`. And work out both new lengths before you replace the old ones, because the second still needs them.

### Cost

Each position takes four comparisons, two for each of its values. That is O(n) time. Only the two lengths and the best are kept, so the space is O(1).
