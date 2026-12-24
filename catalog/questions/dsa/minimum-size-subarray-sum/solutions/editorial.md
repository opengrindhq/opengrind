## Try every starting number

A run can start anywhere, and you don't know how many numbers it needs until you add them up.

So try every start. Walk right from it, adding numbers, and stop when the sum reaches `target`. Every number is positive, so going further only makes a longer run. Keep the shortest run found.

The picture below runs this on `nums = [2, 3, 1, 4, 1, 7]` with `target = 8`. The grid has a cell for every run: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its shortest run. But each walk throws its sum away, and the next one adds most of the same numbers again. When no run reaches the target, 100,000 numbers take about 5 billion additions. That is O(n²) time and O(1) space.

## Sliding window over the numbers

The insight: when a run reaches the target, keep its sum. Take away the left number, and you have the sum of the next run without adding it up again.

So keep a window, the run from `left` to `right`, and its running sum. Take in one number on the right. While the sum reaches the target, measure the window, then drop its left number. When the sum falls below the target, take in the next number.

In the picture below, watch the last steps. The 7 arrives, and three numbers leave one after another. The window is measured before each one goes.

<figure data-figure="window"></figure>

A window that grows on the right and shrinks on the left like this is called a sliding window.

### Why nothing is missed

Both moves are safe because every number is positive.

- **Dropping the left number.** The window just reached the target. The same start with a later end is only longer, so that start is finished.
- **Moving on to the next number.** The window is now below the target. Every shorter run with the same end sums to even less, so none of them needs a look.

So `left` and `right` only ever move forward. The grid holds 21 runs. The window measures five and rules out the rest.

This breaks if a number can be negative. Dropping a number could then raise the sum, and a longer run could sum to less.

### The traps

Drop numbers in a loop, not once. One big number can make several others unnecessary. The picture below drops at most one number each time, on the same list.

<figure data-figure="drop-one"></figure>

The code also needs an answer for when no run reaches the target. Here `best` starts at one more than the length of the list, which no real run can be. If it still holds that at the end, return 0. The picture below shows it with `target = 9` and `nums = [1, 2, 3]`.

<figure data-figure="none-reaches"></figure>

### Cost

There is a loop inside a loop, but `left` never moves back. Each number comes into the window once and leaves at most once. That is at most `2n` moves, so the time is O(n). Only the two ends, the sum and the best length are kept, so the space is O(1).
