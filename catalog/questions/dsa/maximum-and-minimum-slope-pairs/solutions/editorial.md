## One pass with two records

Each pair of neighbours has one slope, so finding the slopes is easy. The hard part is comparing two slopes that are almost the same.

The simplest way is to divide. Work out rise ÷ run for every pair, then take the first largest and the first smallest decimal. For `n` points that is `n - 1` divisions and one look at each result. It is as fast as we can hope for, but it can be wrong.

The picture below runs it on three points that are very far apart. Watch the two decimals.

<figure data-figure="decimals"></figure>

So speed is not the problem. We need the same comparison without the rounding, and that means without the division.

Two slopes are easy to compare when their runs are equal: the larger rise is the larger slope. Any slope can be stretched to a longer run, because taking the same step several times stays on the same line. The picture below stretches two slopes until their runs match.

<figure data-figure="same-run"></figure>

So multiply each rise by the other slope's run, and compare the two results. This is called cross-multiplying. It uses only integers, so it is exact. Here it is on the points that broke the decimals.

<figure data-figure="exact"></figure>

Now the whole method. Keep two records, the largest slope so far and the smallest so far, each as a pair number, a rise and a run. Pair 0 starts as both. Compare every later pair with each record.

One detail first: a pair can go left, and then its run is below zero. Turn the sign of both its rise and its run. The slope is the same, and the run is above zero.

The picture below runs the second example, where the first two pairs go left. Watch the tie at the end.

<figure data-figure="scan"></figure>

### Why it's correct

Every pair is compared with both records, so none is missed. Each comparison is exact, because both runs are above zero and the products are integers. A record moves only to a strictly larger or strictly smaller slope, so the first of several equal pairs keeps it.

Replacing on an equal slope is the easy slip. The picture below runs that version on `[[0, 0], [1, 1], [2, 2], [3, 3]]`.

<figure data-figure="last-tie"></figure>

Forgetting to turn the signs is the other one. Multiplying by a run below zero flips the comparison. On `[[4, 0], [1, 3], [2, -1]]` that mistake returns `[1, 0]`, but the answer is `[0, 1]`.

With only two points there is one pair. The loop never runs, and pair 0 is both answers.

### Cost

There are `n - 1` pairs and each takes a few multiplications, so this is O(n) time. That is no faster than dividing; what we gain is the right answer. Only the two records are kept, so it is O(1) space.

A rise or a run can reach 2 × 10^9, so a product can reach 4 × 10^18. That fits a 64-bit integer in C++ and Java. JavaScript's ordinary numbers are exact only up to about 9 × 10^15, so the products there use BigInt.
