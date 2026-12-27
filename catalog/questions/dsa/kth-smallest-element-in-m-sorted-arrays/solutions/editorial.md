## Gather everything and sort

Each array is in order, but the arrays are not in order with each other. The value in place `k` could be in any of them, at any position.

The simplest way is to forget the arrays. Copy every value into one list, sort it, and read place `k`. The picture below does this on the last example.

<figure data-figure="sort-all"></figure>

Places count from 1 and positions count from 0, so place `k` is position `k - 1`. Reading position `k` instead returns 7 on `example-1`, and the answer is 5.

This is correct, and for 100,000 values it is fast enough. With `N` values in total, the sort takes O(N log N) time and the list takes O(N) space. But it puts all `N` values in order when we need only the first `k`. It also makes no use of the order we were given.

## Heap over the array fronts

Start with an easier question: which value is the smallest of all? Call the first value of an array that we have not taken yet its front. An array never goes down, so nothing in it is smaller than its front. The picture below crosses out every value this rules out.

<figure data-figure="fronts"></figure>

So the smallest value left is always one of the fronts. That stays true after we take it, as long as the next value in its array becomes the new front. Do this `k` times, and the last value taken is the answer.

Each time, we need the smallest of the fronts. A min-heap is a structure that hands back its smallest item quickly, so keep the fronts in one. Next to each value, store which array it came from and its position there. Then we know which value comes next.

The picture below runs this. Watch the blue fronts move right, and the places fill from the left.

<figure data-figure="take-fronts"></figure>

Merging many sorted lists this way is called a k-way merge. Here we stop it early, at place `k`.

### Why it's correct

Every value not yet taken is a front, or sits behind a front that is no larger. The heap holds every front, so its smallest is the smallest value left. The values come out in order, and the one taken at step `k` belongs in place `k`.

Equal fronts can go in either order, because each takes one place. When an array runs out, nothing replaces its last value, and the heap gets one smaller.

The usual mistake is to take a front and put nothing in its place. The picture below shows it on `runs-ahead-trap`, where two of the smallest values are in the same array.

<figure data-figure="dropped"></figure>

### Cost

Call the number of arrays `M`. The heap never holds more than `M` values, so space is O(M).

Building the heap from the first fronts takes O(M) time. Each of the `k` steps takes one value out and puts at most one in, which is O(log M). The total is O(M + k log M). Adding the first fronts one at a time, as some of the code does, can take O(M log M) instead.

When `k` is small, most values are never looked at. Even when `k` is `N`, each step works on a heap of `M` fronts, not on all `N` values.
