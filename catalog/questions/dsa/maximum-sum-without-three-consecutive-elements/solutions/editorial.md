## One best sum for each run

Every value is positive, so we would like to take them all. The rule makes us skip some, and it is hard to see which.

### Try every choice

Each element is taken or skipped. We could write down every way to do that, throw out the ones with three side by side, and add up the rest. Each new element doubles the number of ways. For 10,000 elements that never finishes.

### A rule that is too strict

It is tempting to never take two neighbours at all. Then two sums are enough. The picture below tries it on `[1, 5, 5, 1]`. Watch the two fives.

<figure data-figure="pairs"></figure>

The rule returns 6, but taking both fives gives 10. A pair is allowed. Only the third element in a row is not. So we need to know a little more about what came just before.

### What the next element needs to know

Call the taken elements that stand side by side at the end of a choice its **run**. A run can be none, one or two elements long. **Two choices that end with the same run have the same moves ahead, so only the one with the larger sum matters.**

The picture below sorts the eight choices for the first three elements of `[4, 1, 1, 9, 2]` by their run. Watch how few are left at the end.

<figure data-figure="endings"></figure>

So keep three sums, and forget the choices behind them:

- `skip`: the best sum when the latest element is skipped, so there is no run.
- `one`: the best sum when the run is one element long.
- `two`: the best sum when the run is two elements long.

For a new element `x`, there are only these moves:

- **Skip it.** This is allowed after any run. The new `skip` is the largest of the three old sums.
- **Take it after `skip`.** The new `one` is the old `skip` plus `x`.
- **Take it after `one`.** The new `two` is the old `one` plus `x`.

Taking it after `two` would make three side by side, so we never do it. The picture below fills one column for each element. Watch the red box: its sum can only be carried into `skip`.

<figure data-figure="scan"></figure>

### Why nothing is missed

Every allowed choice ends with one of the three runs, and it got there by one of the moves above. For each run we keep the best sum. The last element may be skipped or taken, so the answer is the largest of the three.

Before the first element only `skip` is possible, with sum 0. The other two start at minus infinity, so they can't win before they are real.

All three new sums must come from the old ones. If `skip` is overwritten first, `one` reads the new `skip`, and a run never has to end. On `[2, 3, 4]` that returns 9, the whole list, where the answer is 7.

Keeping the best answer for each way to end, and building the next from it, is called dynamic programming.

### Cost

Each element takes a few additions and comparisons, so this is O(n) time. Only three sums are kept, so it is O(1) space.
