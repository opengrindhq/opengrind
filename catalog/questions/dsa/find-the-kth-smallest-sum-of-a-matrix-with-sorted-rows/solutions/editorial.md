## Try every choice and keep the k smallest

One number from each row sounds small, but the choices multiply. Two numbers a row and three rows make 8 choices. Forty numbers a row and forty rows make 40⁴⁰.

The simplest method tries them all. Add up each choice, and hold on to the `k` smallest sums seen so far. When a new sum makes one too many, throw out the largest.

The picture below does this on the first example, with `k = 5`. Watch the crosses: each one is a sum that has five smaller sums already.

<figure data-figure="every-choice"></figure>

In code, the kept sums sit in a max-heap, a structure that hands back its largest entry quickly. The answer is the largest of the `k` kept.

This is correct, because no choice is skipped. With `m` rows of `n` numbers there are nᵐ choices, and each takes `m` additions and a heap step. So the time is O(nᵐ × (m + log k)). The heap needs O(k) space, plus O(m) for the current choice. It is hopeless for 40 rows.

## Merge the rows one at a time, keeping the k smallest sums

Try the rows in order, and look at the sums after each one. Suppose four sums are left and `k` is 3. Can the largest of them still matter?

Every later row adds a number to it. But the same number can be added to the three smaller sums too, and they stay smaller. The picture below shows this on the last example, after its first row.

<figure data-figure="cut-one"></figure>

So a sum with `k` others no larger can be thrown away at once, however many rows are left. That gives the method: start with the single sum 0. For each row, add every number in it to every sum we hold, sort the results, and keep the first `k`.

The picture below runs it on the same example. Watch the left side of the grid: it never has more than three sums, so the work for each row stops growing.

<figure data-figure="keep-k"></figure>

Four rows of four numbers have 256 choices. We worked out 4 + 12 + 12 + 12 = 40 sums.

### Why nothing is missed

Take any sum we crossed out. At that moment, at least `k` other sums were no larger. Finish all of them with the same picks from the remaining rows, and that is still true. So `k` full sums are no larger than anything the crossed-out sum could become, and the `k`th smallest comes out right without it.

When two sums tie at the cut, either may go. Their totals are equal, so the answer is the same.

### Equal sums are still separate

A tie is not a repeat to clean up. Two different choices with the same total take two places in the order. The picture below uses `mat = [[1, 2], [1, 2]]` and `k = 3`, and keeps only one copy of each sum.

<figure data-figure="drop-repeats"></figure>

### Cost

We hold at most `k` sums, and a row has `n` numbers, so each row makes at most `k × n` new sums. Sorting them costs O(kn log(kn)). Over `m` rows the time is O(m × kn log(kn)). At the limits that is 40 sorts of 8,000 numbers. The new sums of one row take O(kn) space.
