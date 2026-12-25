## Extend a run from every start

Every value is positive, so stretching a run adds to its score, until a value repeats. What's hard is that you don't know where the best run starts.

So try every start. Walk right from it, adding values to a sum and to a set, a collection that tells us at once whether a value is in it. Stop at the first value the set already holds. Every run that goes further holds both copies too, so none of them counts.

The picture below walks the first example. The grid has a cell for every run: its row is the start, its column the end. Each step settles one row.

<figure data-figure="every-start"></figure>

This is correct, because the best run starts somewhere, and every start is tried. But look at the last three walks. They only read values that the walk before them had already added up.

On a long list that waste is large. With 100,000 values and runs up to 10,000 long, it takes close to a billion steps. The time is O(n · L), where L is the length of the longest run without a repeat. The set needs O(L) space.

## Slide a window

The insight: when a value repeats, only its old copy and the values before it must go. The rest is free of repeats and already added up, so keep it.

Call the run we keep the window. We hold its left end, its sum, and the set of values in it. Take the next value on the right. If the set already holds it, drop values from the left until the old copy is gone.

The picture below shows that moment on the fourth example, which is the first four values of the first one. A second 1 has just arrived. Watch the 3 leave first. A run has no gaps, so we can't take the old 1 from the middle and keep the 3.

<figure data-figure="make-room"></figure>

Each drop is one subtraction, so the sum is never added up again from the start. Then the new value joins, and we compare the sum with the best so far.

The next picture runs the whole first example. Each step settles one column of the grid: every run with the same end.

<figure data-figure="window"></figure>

This technique is called a sliding window.

### Why nothing is missed

For each right end, the window reaches as far left as it can. A run that starts earlier holds a repeat, so it doesn't count. A run that starts later leaves out some values, and all values are positive, so its sum is lower. So the best run for every end gets measured, and the best of those is the answer.

### Two traps

The first is to look for the longest run. The picture below uses a list with one big value, 50. The window ends up five values long, but the best run has only four.

<figure data-figure="heaviest"></figure>

So compare sums at every step, not lengths.

The second trap comes with a common variant. It keeps the last position of every value, not a set, and jumps the left end just past the old copy. That copy may already lie before the window.

On `[5, 1, 1, 5]`, the second 1 has pushed the left end past the first 5. When the last 5 arrives, a careless jump goes back to the first 1. The run then holds both 1s and scores 7, but the answer is 6. So jump only when the old copy is inside the window. With a set this can't happen, because the set holds only what is in the window.

### Cost

Each value joins the window once and leaves at most once. So there are at most 2n joins and drops, and the time is O(n). The set never holds more than the number of different values, at most V, the largest value allowed. So the space is O(V), here at most 10,000 values.
