## Swap each value into place

Making `b` match `a` is easy. The hard part is knowing that no shorter plan exists.

Start with the plain way. Go through the positions from left to right. When `b` holds the wrong value, search the rest of `b` for the right one and swap it in. Work on a copy, so the input stays as it was.

The picture below does this on the fourth example. Watch what each swap brings home: sometimes one value, sometimes two.

<figure data-figure="swap-home"></figure>

Every swap puts a value in its final place, so at most `n - 1` swaps are needed. This count is also the fewest possible, but nothing here proves it yet.

Each wrong position searches the rest of the array. That is O(n²) time in the worst case, about 500,000 looks for 1,000 values. The copy takes O(n) space.

## Map values to targets and count loops

We only need the number of swaps. Can we find it without moving anything?

Ask where each value of `b` belongs. A map from each value of `a` to its position answers that at once. Draw an arrow from the place a value is to the place it should be.

<figure data-figure="loops"></figure>

The arrows always form separate loops. The standard name for one is a cycle. A value that is already home makes a loop of one.

Now think of a swap as something that changes loops. It only trades where two arrows end. On one loop, that cuts the loop in two. On two loops, it joins them. The picture below tries one swap of each kind on the same arrows.

<figure data-figure="one-swap"></figure>

**A swap adds at most one loop, and a finished array has `n` loops, one for each position.** So we need at least `n` minus the number of loops we start with.

We can always reach that number. Any swap that sends a value home cuts one position off its loop. So a loop of `k` positions takes `k - 1` swaps, and the last of them sends two values home.

### Counting the loops

So the code only has to count loops. Start at a position, follow the arrows, and mark each position on the way. When you reach a marked one, the loop has closed.

<figure data-figure="walk-loops"></figure>

Then try the next position as a start. If it is marked, its loop was already counted, so skip it. The last picture tries every start and keeps the bill below: a cell for each position, with one crossed out for each loop.

<figure data-figure="count-swaps"></figure>

Six positions less three loops leaves 3 swaps.

### Where near-misses break

It is tempting to count the positions that differ and halve that. This works only when every loop has two positions. On `a = [1, 2, 3]` and `b = [2, 3, 1]`, three positions differ, and half of that rounds down to 1. They form one loop of three, so the answer is 2.

Counting pairs that are out of order answers a different question, where only neighbours may swap. On `a = [1, 2, 3, 4, 5, 6]` with `b` reversed, there are 15 such pairs. Swapping the ends inward takes only 3 swaps.

### Cost

Building the map takes one pass over `a`, and finding the targets takes one pass over `b`. Each position is then marked once. That is O(n) time. The map, the targets and the marks take O(n) space.
