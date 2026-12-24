## Check every triple

One comparison tells you whether three lengths make a triangle. The hard part is how many sets of three there are.

The simplest way is to try them all. For each set, find the longest length and add the other two. Count the set when that sum is more than the longest.

The picture below walks `nums = [6, 2, 7, 4, 3]`. The grid has one cell for every triple: the row holds two of the lengths, the column the third. Under it, the two shorter sides lie end to end above the longest one. Watch for the sum that only matches it.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But each sum settles a single cell. A list of 1,000 lengths has about 166 million triples. That is O(n³) time and O(1) space, which is too slow.

## Fix a pair, binary search for the third

Sort the lengths first. Then a pair at positions `i < j` is always the two shorter sides, and any later length can be the longest.

The later lengths only grow. So the ones that close with this pair come first, and the ones that are too long come after. All we need is the first length that is too long. Binary search finds it: look at the middle, and drop the half that can't hold the boundary.

The picture below runs this on the same list. Each step settles one row of the grid. The bracket covers the lengths that close.

<figure data-figure="one-pair"></figure>

The boundary is the first length equal to the sum or above it. Equal must count as too long: on `[2, 2, 4]` the shape is flat, and the answer is 0.

A pair can also start with a 0. Then the boundary may sit at `j` or before it, so take 0 instead of a negative count.

There are about n²/2 pairs, each with one search. That is O(n² log n) time. The sorted copy takes O(n) space.

## Fix the longest, close in with two pointers

We can also drop the search, by fixing the longest side instead of the pair.

Sort the lengths and fix one as the longest. Put `i` on the smallest length and `j` on the one just before the longest. Add the two:

- **The sum reaches past the longest.** Every length between `i` and `j` is at least as long as the one at `i`. So each of them also reaches past with `j`. Count all `j - i` pairs at once, then move `j` left.
- **It doesn't.** `j` already holds the longest partner left. So the length at `i` fails with every other partner too. Move `i` right.

When `i` and `j` meet, fix the next longest side. Moving two ends toward each other like this is called two pointers.

The picture below runs this on the same list. Each column of the grid is one longest side, and we start with the last. Watch the first sum: 2 + 6 passes 7, so three cells turn green together. The first approach took ten sums here; this one takes six.

<figure data-figure="close-in"></figure>

### Why nothing is missed

A pair leaves the search only when it has been counted or ruled out. Moving `j` left is safe, because all its pairs with the lengths left were just counted. Moving `i` right is safe, because its best partner has already failed.

Which side you fix matters. Fix the shortest instead, and a sum no longer settles a run. With the shortest fixed, a longer middle side raises the sum, but a longer third side raises what it must beat. On `[3, 4, 5, 8, 9]`, one such sweep returns 3, but the answer is 5.

### Cost

Sorting takes O(n log n). Each longest side then costs one sweep, and every step moves `i` or `j` inward, so a sweep has fewer than `n` steps. That is O(n²) time, at most about 500,000 sums for 1,000 lengths. The sorted copy takes O(n) space.
