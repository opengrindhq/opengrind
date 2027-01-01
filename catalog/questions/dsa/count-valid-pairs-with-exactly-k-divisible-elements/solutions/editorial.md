## Scan the array for each pair

Two things are easy to mix up here. The pair is chosen by position, but the interval is made of values. An element counts when its value lies between the two, wherever it sits.

The direct way follows the rule as written. Take every pair of positions with `arr[i] <= arr[j]`. Then read the whole array and count the elements that `x` divides and whose value is between `arr[i]` and `arr[j]`.

The picture below does this on the first example, where `k` is 2 and `x` is 2. The shaded band is the interval. Watch the pair at positions 0 and 3. The elements 4 and 6 sit between them in the array, but their values are outside the band.

<figure data-figure="every-scan"></figure>

This is correct, because every pair gets its own full count. But 1,000 elements make about 500,000 pairs, and each one reads 1,000 elements. That is O(n³) time, up to 500 million checks, with O(1) space.

## Prefix count by value

Each scan asks the same kind of question: how many multiples of `x` have a value from `lo` to `hi`? The array never changes, so that work can be done once.

Suppose we know how many multiples have a value up to `v`, for every `v`. Then the count up to `hi` holds everything we want, plus the multiples below `lo`. Take those away and the interval is left:

`inside = pref[hi] - pref[lo - 1]`

These running totals are called prefix counts, or prefix sums. Here they are indexed by value, not by position.

To build them, first put each multiple of `x` in the box for its own value. Then go left to right, adding each box's left neighbour into it. In the picture below, the box for 4 starts with one multiple. It becomes 2 when the count on its left is added.

<figure data-figure="running-counts"></figure>

Now go over the pairs again. The next picture shows the same six pairs as before. The pair is tinted in `arr`. Watch the two tinted boxes of `pref`: reading them replaces the whole scan.

<figure data-figure="two-reads"></figure>

### Why it's correct

Every multiple counted in `pref[lo - 1]` is also counted in `pref[hi]`, because `lo` is at most `hi`. So the subtraction removes exactly the multiples below `lo`. What remains has a value from `lo` to `hi`, both ends included. Equal elements are each counted, since a box adds one for every copy.

The `- 1` matters. Subtracting `pref[lo]` also removes the elements equal to `lo`. On `arr = [5, 5, 5]` with `k = 3` and `x = 5`, every interval would then hold 0 multiples. The answer would come out as 0, not 3.

The smallest value is 1, so `lo - 1` is never below 0.

### Cost

Building `pref` takes one pass over the array and one over the values. Each pair then takes constant work. With `M` as the largest value, the time is O(n² + M). That is about 500,000 pairs and 10,000 boxes at the limits. The stored counts take O(M) space.
