## Check every triple

The longest sticks give the largest perimeter, but they may not close into a triangle. One giant stick is enough to spoil them.

The simplest way is to try every group of three. Find the longest stick of the three and add the other two. If that sum is more than the longest, the three form a triangle, so compare its perimeter with the best so far.

The picture below walks the first example, `nums = [3, 6, 2, 3]`. The two shorter sticks lie end to end above the longest. Watch for the sum that only matches it.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But each sum settles a single triple, and 10,000 sticks make about 167 billion of them. That is O(n³) time and O(1) space, which is too slow.

## Sort, then test from the longest down

Pick one stick to be the longest side. Its best chance of closing is with the two longest partners it can have. If even those two don't reach past it, no other pair will.

Sorting puts those two partners just below it. So one sum settles every triple with that longest side.

Start with the longest side of all, and add the two just below it:

- **The sum doesn't reach past the longest.** That side can't be the longest side of any triangle. Drop it and test the next one down.
- **The sum reaches past it.** These three are the answer, so stop.

The picture below runs this on `nums = [4, 12, 2, 7, 1, 3]`. The grid has a cell for each of the 20 triples, with one column for each longest side. Watch how one sum at the top of a column crosses out all of it. Three sums are enough here.

<figure data-figure="from-the-top"></figure>

This is a greedy algorithm: it takes the first choice that works and never looks back.

### Why nothing is missed

A dropped side has failed with its two longest partners. Every other pair adds up to the same or less, so it fails too.

When a triple closes, it holds the three longest sides still in the list. Any other triple left swaps some of them for sides no longer than they are. So its perimeter can't be larger.

Two slips break this. Testing only the three longest sticks and then giving up returns 0 on `[100, 3, 3, 3]`, but the answer is 9. Accepting a sum that only matches returns 6 on `[1, 2, 3]`, where the shape is flat and the answer is 0.

### Cost

Sorting takes O(n log n) time. The walk down does at most `n - 2` sums, so the sort decides the total: O(n log n). The sorted copy takes O(n) space.
