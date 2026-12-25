## Extend from every start

The longest switching part can start anywhere, and nothing in the array says where. Call a switching part a run.

First, make the rule easy to check. Neighbouring even positions are two apart, and so are odd ones. So a new value fits when it equals the value two places back. The first two values of a run always fit, because nothing in the run is two places back from them.

Now try every start. Extend the run while the next value fits, and keep the longest length. The picture below does this on the first example. Watch the red cells.

<figure data-figure="every-start"></figure>

This is correct, because every start is tried. But runs from nearby starts overlap, so the same checks repeat. If one run fills an array of 100,000 values, that adds up to about 5 billion checks. The time is O(n²) and the space is O(1).

## Grow the run or restart it

In that picture, one mismatch stopped four starts in turn. We can handle all of them with the one check that found it.

Read the values once and remember where the current run starts. When the new value equals the one two places back, the run grows. On a mismatch, the next run starts one place before the new value.

The picture below uses the same rows. Watch which starts are crossed out at the mismatch.

<figure data-figure="one-pass"></figure>

There the mismatch came at the end. Below it comes early, and the longest run starts one place before it.

<figure data-figure="after-restart"></figure>

### Why nothing is missed

Take a mismatch between a new value and the value two places back. No run can hold both. So every start from the current run's start up to that earlier value stops here, and the current run is the longest of them. Starts before it stopped at an earlier mismatch, and we counted their longest run then.

The start just before the new value comes after that earlier value, so it gets past. It holds two values, and any two fit. Starting at the new value itself would give the same run without its first value.

So after each value, we hold the longest run that ends there. The longest run of all ends somewhere, so we count it.

### The traps

Restarting at the new value looks natural, but it is one place late. The picture below runs that slip on the same array, `[1, 2, 3, 2, 3, 2]`. It returns 4, and the answer is 5.

<figure data-figure="late-restart"></figure>

The name suggests that neighbours must differ. They needn't: five equal values are one run of 5. The next picture shows a slip that starts again at every equal pair and returns 2.

<figure data-figure="equal-values"></figure>

An array of one value has nothing to compare. The best length starts at 1, so that is the answer.

### The cost

Each value is read once and compared once, so the time is O(n), which is 100,000 steps instead of billions. We keep a start and two lengths, so the space is O(1).

This is a sliding window: the run is the window, its right end moves one value at a time, and a mismatch moves its left end.
