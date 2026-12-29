## Add up the distance from every number

One target is easy: a number that is 3 away from it needs 3 steps. The hard part is that there can be as many targets as numbers, and each target changes every distance.

The simplest way starts again each time. For each target, add up `|value - target|` over the whole list.

The picture below runs this on `[6, 2, 7, 3, 2]` with targets 5, 2 and 8. Each number fills that many squares of its row. Blue squares are steps up to the target, and orange ones are steps down to it.

<figure data-figure="every-distance"></figure>

This is correct, because every number's distance is counted. But 100,000 numbers and 100,000 targets make 10 billion distances. That is O(n × m) time for n numbers and m targets, which is too slow. Beyond the answers, it needs O(1) space.

## Sort, then prefix sums with a binary search

In that picture, blue and orange rows are mixed. Sort the numbers, and each colour becomes one block: the numbers at or below the target come first, and the ones above it come last.

A block doesn't need counting row by row. Its size and its sum are enough:

- **Blue:** `count × target` squares are needed, less the sum the rows already hold.
- **Orange:** the sum the rows hold, less the `count × target` squares they keep.

The order never depends on the target, so we sort once and prepare the sums once. Box `k` holds the sum of the `k` smallest numbers. These running totals are called **prefix sums**.

<figure data-figure="kept-sums"></figure>

Now each target needs only its count: how many numbers are at most the target? The list is sorted, so looking at the middle number settles half of what is left. This is **binary search**. Watch the white boxes, which are the numbers not settled yet.

<figure data-figure="find-split"></figure>

With the count known, one box of the kept sums gives the blue rows' sum. The whole sum less that box gives the orange rows' sum. The picture below puts it together on the same three targets.

<figure data-figure="two-blocks"></figure>

The answers are 11, 10 and 20, as before, but no row was counted on its own.

### Why it's correct

Every number is either at most the target or above it, so its distance is counted once, with the right sign. A number equal to the target adds `target` to the block and `target` to the sum, so it costs nothing.

Three slips are close to this code:

- **Counting only the numbers below.** Larger numbers must come down, and those steps count too. On `[1, 5]` with target 3, this returns 2, but the answer is 4.
- **One absolute value around the whole sum.** `|n × target - total|` lets blue and orange cancel. On the same input it returns 0.
- **Forgetting to sort.** The search and the sums both rely on the order. On `[9, 2, 7, 4, 4, 1]` with target 4, the unsorted version returns -3, but the answer is 13.

### Cost

Sorting takes O(n log n) time, and the kept sums take one pass. Each target then costs one binary search, O(log n), and a few sums. In total that is O(n log n + m log n) time. The sorted copy and the kept sums take O(n) space.

The sums can reach 100,000 × 1,000,000,000, so C++ and Java need 64-bit integers.
