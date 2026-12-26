## Add up every run

Any run could qualify, so we have to test them all. The hard part is doing that without adding the same numbers again and again.

One thing gets simpler first. A run's average is its sum divided by `k`. So the average is at least `threshold` exactly when the sum is at least `k × threshold`. Call that number the target. It is the same for every run, and comparing with it needs no division and no fractions.

The simplest method takes each starting position and adds up the `k` numbers from there. The picture below does this for the fourth example, where the target is `3 × 5 = 15`. The grid has one row for each run. Watch how much of it turns orange: those numbers were already added for an earlier run.

<figure data-figure="every-run"></figure>

This is correct, because no run is skipped. But there are `n - k + 1` runs, and each one costs `k` additions. That is O(n × k) time and O(1) space. With 100,000 numbers and `k = 50,000`, it is about 2.5 billion additions.

## Slide one running total along the array

Put two neighbouring runs side by side. Only the first number of the old run and the last number of the new one differ. Everything between them is in both.

So we never need to add a run up again. Keep its sum, add the number that enters, and take off the number that leaves.

The picture below uses the same list. Watch the grid: after the first row, each run reads only one new number, in blue. The grey numbers are carried over in the sum.

<figure data-figure="slide"></figure>

This method is called a sliding window, here one of fixed size. The window is the run we are looking at.

### Why it is correct

The sum starts as the sum of the first run. Each move makes the one change that turns that run into the next, so the sum is right every time we test it. The loop ends when the last number has entered, so every run is tested once.

Four mistakes are common:

- **Comparing the sum with `threshold`.** In `sum-not-average-trap`, the run `[1, 2, 3]` sums to 6. That is more than 3, but its average is only 2.
- **Leaving out equal averages.** In `exact-average-trap`, two of the three runs average exactly 5. A test with `>` misses both.
- **Never testing the first run.** The loop starts by moving on, so the first run needs its own test before it. In the third example, the first run is the only one.
- **Forgetting the number that leaves.** The sum then covers more than `k` numbers. In `long-run-below` it grows until it reaches the target, though no run qualifies.

### Cost

The first run costs `k` additions. Each of the other `n - k` runs costs one addition and one subtraction. That is O(n) time, whatever `k` is. We keep only a few numbers, so the extra space is O(1).
