## Sort the negatives of every run

Each run of `k` neighbours has its own ranking of negative values. When the run moves one place, that ranking can change anywhere.

The simplest way is to rank every run from scratch. Collect its negative values, sort them, and read the one at place `x`. If there are fewer than `x`, the beauty is 0.

The picture below walks a list with `k = 3` and `x = 2`. Watch place 2 of the sorted negatives. The first run holds -50 twice, and each copy takes a place, so its beauty is -50.

<figure data-figure="sort-runs"></figure>

It is correct, because the sorted negatives are the ranking the question asks about. But look at the orange cells. They were read for the run before, and are now read again, with every negative among them sorted again.

Each run costs up to O(k log k), and there are `n - k + 1` runs. That is O(n · k log k) time and O(k) space, too slow for 100,000 values and a long run.

## Tally each value, then walk the negative tallies

Two neighbouring runs share all but one value each. One value comes in on the right, and one goes out on the left. We want to keep what we know about the rest.

A sorted list is costly to keep up to date. But the values are small: a negative can only be one of 50 numbers, from -50 to -1. So keep a tally for each value, the number of copies in the current run. A value coming in adds one to its tally, and a value going out takes one away.

**The tallies already are the sorted order.** Reading them from -50 upward visits the negatives from smallest to largest, copies counted. So add them up as you go. The value where the total first reaches `x` is the beauty.

The picture below runs this on the same list. The pointers `in` and `out` mark the tallies that changed. The orange tallies are the ones walked, and the green one is where the total reached `x`. The walk always starts at -50.

<figure data-figure="slide-tally"></figure>

In the grid, each value is read once as it comes in and then carried over in grey. Sorting read the same values up to three times.

Keeping a count while a fixed-length stretch moves along is called a sliding window. The stretch is the window. The tallies are a counting array.

### Why it is correct

After each move, the tallies count exactly the values inside the run. The total at a value is then the number of negatives at or below it. The first value where that total reaches `x` is the `x`-th smallest. If the walk passes -1 with a total below `x`, the run has too few negatives, and the beauty stays 0.

Three slips break it:

- **Forgetting the value that goes out.** On the list in the picture, the second run would still count both copies of -50. It would answer -50 in place of -47.
- **Counting each value once.** On `[-2, -2, -2, 5]` with `k = 3` and `x = 2`, that finds one negative in each run and answers 0. The answer is -2 both times.
- **Walking from -1 down.** That finds the `x`-th largest negative. On `[7, 2, -1, -3, -5, -9, -12]` with `k = 3` and `x = 1`, the second run would answer -1 in place of -3.

### Cost

Each move changes at most two tallies, and each full run walks at most 50. That is about 50 · n steps, so O(n) time: the 50 doesn't grow with the list or with `k`. There are always 101 tallies, so the extra space is O(1), apart from the answers.
