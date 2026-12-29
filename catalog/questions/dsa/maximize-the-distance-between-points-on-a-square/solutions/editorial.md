## Search every set with pruning

One point can be a good choice in one set and a bad one in another, so we can't judge the points one at a time.

It is tempting to try. Ask for some distance, go through the list, and keep every point that is at least that far from the points kept. If too few are kept, ask for less. The picture below runs this on `greedy-trap`, with points A, B and C and `k = 2`. Watch which point is kept first.

<figure data-figure="first-fit"></figure>

A is kept only because it is first in the list. It sits between B and C, and nothing ever takes it out again.

So try sets, not points. The plain way measures every set of `k` points and keeps the highest score. It is correct, because no set is missed. For 12 points and `k = 6` there are 924 sets, each with 15 distances to look at. Most of that work repeats, because many sets share the same bad pair.

### One short distance is enough

The score of a set is its smallest distance. Adding a point brings new distances, but the old ones stay. So **a score can fall as a set grows, and it can never rise**.

The picture below shows what that saves in the second example.

<figure data-figure="one-short-distance"></figure>

So build each set one point at a time. For each point, find the nearest point already in the set. The new score is the smaller of that distance and the score so far. If it doesn't beat the best score found, drop the point and every set that would have followed.

After trying a point, take it out and try the next one. Building a set this way, with each choice undone afterwards, is called backtracking. Dropping hopeless sets early is called pruning.

The picture below runs it on all ten sets. Watch the grid: a cross in a column means the first two points settled it.

<figure data-figure="cut-sets"></figure>

Only four sets were ever measured. The other six were ruled out by one distance each time.

### Why it is correct

Points join in list order, so every set has exactly one way to be built. We stop trying points when too few are left to fill the set. Otherwise, we leave a set out only when some of its points already score no more than the best. The whole set can't score higher than those points do, so it can't beat the best either.

A tie is dropped too. We return the score, not the points, so a second set with the same score adds nothing.

Check a new point against every point in the set, not only the last one added. In `mixed-edges`, checking only the last one returns 82, but the answer is 66. The points come in no special order, so the nearest one may have joined first.

### Cost

The table of distances takes O(n²) time and space.

In the worst case, nothing is dropped early. Count every set that can still be filled, from empty to full: that is C(n + 1, k), the number of ways to choose `k` things from `n + 1`. Each one compares its newest point with fewer than `k` others. So the search takes O(C(n + 1, k) × k) time. For 12 points that is at most 1,716 sets.

Pruning usually leaves far fewer, but no simple formula says how many. A good set found early drops more of the rest. The set being built holds at most `k` points, so the space stays O(n²).
