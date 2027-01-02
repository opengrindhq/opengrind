## Try each element as the largest

The elements that fit together can sit anywhere in the array. There are far too many groups to try them all.

But we don't have to compare every two chosen values. Only the largest and the smallest matter. If those two differ by at most 5, so do any two values between them.

So pick one element and call it the largest. The chosen values must then lie between `largest - 5` and `largest`. Every element in that band fits, so choose them all. Nothing else can join.

One of the elements is the largest in the best choice, so we try each in turn. The picture below does this on `[4, 20, 9, 12, 5]`. Watch which points fall inside the shaded band.

<figure data-figure="each-largest"></figure>

Equal values need no special care. Each copy is its own element, and each copy is counted.

This is correct but slow. For every element, we look at all the elements again. That is O(n²) time and O(1) space. With 100,000 elements it is 10 billion looks.

## Sort, then slide a window

The band keeps collecting values from all over the array. Sorting fixes that. In sorted order, the values that fit together are neighbours, as the picture below shows for 4, 5 and 9.

<figure data-figure="side-by-side"></figure>

So the answer is the longest run of neighbours whose first and last values differ by at most 5.

Build the run by adding the sorted values one at a time. The newest value is always the largest. Drop values from the low end of the run while they are more than 5 below the newest.

**A dropped value never comes back.** Later values are at least as high as the newest one, so it is too low for them too. The start of the run only moves forward.

A run whose two ends both move forward like this is called a sliding window. The picture below walks the same example. Watch the crossed cells of the grid: those are the runs we never check.

<figure data-figure="slide"></figure>

The first approach looked at elements 25 times here. This one makes 9 checks after the sort.

### Why nothing is missed

Every value gets its turn as the newest. At that moment, everything before the run has been dropped for being too low. So the run is the longest one that ends at this value. The best choice ends at some value, so its length is among those we compare.

### The traps

**Forgetting to sort.** Then the first value of the run may not be its smallest. On `[10, 1, 2, 3]` the code only asks if the newest value is too far above 10. It never is, so 10 stays, and the code returns 4. The answer is 3.

<figure data-figure="unsorted"></figure>

**Comparing only neighbours.** Small steps add up. In the values from 1 to 10, each is 1 above the last, but 10 is 9 above 1. Checking neighbours alone returns 10, and the answer is 6.

**Refusing a difference of exactly 5.** The rule says at most 5. On `[1, 6]` both can be chosen, but a strict check returns 1.

### Cost

Sorting takes O(n log n) time. After that, each value is added once and dropped at most once, so the walk is O(n). The total is O(n log n). The sorted copy takes O(n) space.
