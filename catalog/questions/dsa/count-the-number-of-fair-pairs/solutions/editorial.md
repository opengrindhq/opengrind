## Check every pair

A fair sum has to pass two tests: not too small, and not too large. The fair pairs can be anywhere in the list.

The simplest way is to add up every pair. Count the pair when its sum is from `lower` to `upper`, with both bounds included.

The picture below does this on the last example. The grid has one cell for each pair. Watch the colours: green sums are fair, orange ones are below `lower`, and blue ones are above `upper`.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow. We need one sum to settle many pairs.

## Sort, then count from both ends

Two bounds at once are awkward, so take them one at a time. Count every pair with a sum up to `upper`. Some of those are below `lower`, so count them too and take them away. What is left is fair.

Now we only need a fast way to count the pairs up to one limit. Sort the list first. This is safe: sorting moves the numbers, but every pair of numbers is still there once.

Add the smallest number and the largest. There are two cases:

- **The sum is within the limit.** The smallest number fits even with its largest partner, so it fits with every partner. Count them all, `hi - lo` pairs, and move `lo` up.
- **The sum is above the limit.** The largest number is too big even with its smallest partner, so it is too big with every partner. Count none of them, and move `hi` down.

Either way, one number is finished. Repeat until the two ends meet. Moving two ends toward each other like this is called two pointers.

The picture below makes both walks on the last example. In the first, watch a whole row turn green or a whole column turn blue after one sum. In the second, the pairs below `lower` are crossed out of the green.

<figure data-figure="two-walks"></figure>

The first walk counts 7 pairs and the second takes back 2, so 5 are fair.

### Why nothing is missed

Each step finishes one number, and settles every pair it still had. So each pair is settled exactly once in each walk. A fair pair is counted in the first walk only. A pair below `lower` is counted in both, so it cancels out. A pair above `upper` is counted in neither.

### The traps

The second limit is `lower - 1`, not `lower`. A sum of exactly `lower` is fair, so it must not be taken away. On `nums = [1, 2]` with both bounds 3, using `lower` returns 0, but the answer is 1.

The count also outgrows 32 bits. A list of 100,000 equal numbers can have 4,999,950,000 fair pairs. In C++ and Java, keep the count in a 64-bit integer.

### Cost

Sorting takes O(n log n) time. Each walk takes `n - 1` steps, because every step finishes one number. The sort is the larger part, so the total is O(n log n). The sorted copy takes O(n) space.
