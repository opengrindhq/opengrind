## Scan the weights on every pick

A plain random index is easy: every index is equally likely. Here, an index with weight 9 must come back nine times as often as one with weight 1. The only tool we have treats all its results the same.

So don't draw an index. Draw a number, and give heavier indexes more numbers. With `w = [4, 1, 3, 2]`, the weights add up to 10, so take the numbers 1 to 10. The picture below deals them out.

<figure data-figure="stretches"></figure>

Each index owns a stretch as long as its weight. Every number is equally likely, so every index gets exactly its share.

A pick now draws a random number `r` from 1 to the total and finds who owns it. The simplest way is to walk the weights from the front. If the number is past this index's stretch, subtract the weight and look at the next one.

The picture below makes four picks this way.

<figure data-figure="scan"></figure>

It is correct, but every pick may read the whole list. That is O(n) time per pick. With 10,000 weights and 10,000 picks, it can reach 100 million steps. The object keeps the weights, so it takes O(n) space.

## Running totals and a binary search

The stretches never change between picks, yet the scan works them out again each time. Do that work once, when the object is made.

One number describes each stretch: where it ends. That is the weights added up so far, a running total. A list of these is called **prefix sums**. The picture below builds it.

<figure data-figure="build"></figure>

The owner of `r` is the first index whose end is at or past `r`. Weights are positive, so the ends only grow. That means one look at a middle end rules out a whole side:

- If the middle end is before `r`, that index and all before it are out.
- If it is at or past `r`, that index may be the answer. Everything after it is out.

This is a **binary search** for the first end that is large enough. The picture below runs it on the same four picks. Watch the last pick, where `r` is itself the end of a stretch.

<figure data-figure="search"></figure>

### Two traps

**The boundary.** A stretch owns its own last number, so an equal end counts. In the last pick, `r = 5` belongs to index 1. A search for an end strictly past `r` would hand it to index 2. Every index would pass its last number on, and `r = 10` would find no end at all. For the same reason, draw `r` from 1, not 0: a 0 would give index 0 an extra number.

**Sorting.** The ends already grow, whatever order the weights are in, so nothing needs sorting. Sorting the weights moves them away from their indexes, as the picture below shows. The test `sorted-trap` catches it.

<figure data-figure="sorted-first"></figure>

### Cost

Building the list reads each weight once, so it takes O(n) time and O(n) space. Each pick halves what is left until one index remains: O(log n). For 10,000 weights, that is at most 14 looks.
