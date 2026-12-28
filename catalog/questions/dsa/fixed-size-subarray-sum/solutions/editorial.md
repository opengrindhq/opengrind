## Add up every run

Any run could be the one that adds up to the target, so we may have to test them all. The hard part is doing that without adding the same numbers again and again.

The simplest method takes each starting position and adds up the `k` numbers from there. If the sum equals the target, return `true`. If no run matches, return `false`.

The picture below does this for the fourth example, with `k = 4` and a target of 12. The grid has one row for each run. Watch how much of it turns orange: those numbers were already added for an earlier run.

<figure data-figure="every-run"></figure>

This is correct, because no run is skipped before a match is found. But there are `n - k + 1` runs, and each one costs `k` additions. That is O(n × k) time and O(1) space. With 100,000 numbers and `k = 50,000`, it is about 2.5 billion additions.

## Slide one run along with a running sum

Put two neighbouring runs side by side. They share all but two numbers: the first of the old run, and the last of the new one. So when the run moves one place, one number enters and one leaves.

That means we never need to add a run up again. Keep its sum, add the number that enters, and take off the number that leaves. Then compare the new sum with the target.

The picture below uses the same array. Watch the blue cells: after the first row, each run reads only one new number. The grey numbers are carried over in the sum.

<figure data-figure="slide"></figure>

The sum is right at every step. It starts as the sum of the first run, and each move makes the one change that turns that run into the next. A match ends the search at once. We return `false` only after the last run has been tested.

This method is called a sliding window, here one of fixed size. The window is the run we are looking at.

Four mistakes are common:

- **Giving up when the sum passes the target.** Numbers can be negative, and a large number can leave. In the picture the sum goes 10, 15, 9, 12, so it passes the target and comes back.
- **Accepting a run of the wrong length.** In `length-trap`, `[1, 2, 3, 4]` with `k = 2` and target 6, the numbers 1, 2, 3 add up to 6. That is three numbers, so the answer is `false`.
- **Never testing the first run.** It has no number entering, so it needs its own test before the loop. In `single-yes` it is the only run.
- **Stopping one run early.** The last run is worked out but never compared. The picture below shows it on `last-window`.

<figure data-figure="last-run-missed"></figure>

The first run costs `k` additions. Each of the other `n - k` runs costs one addition, one subtraction and one comparison. That is O(n) time, whatever `k` is. We keep only the sum, so the extra space is O(1).
