## Try every width

Any area can be built as a strip one unit wide. What's hard is finding the pair whose sides are closest, because dividing the area by a width often leaves a remainder.

The direct way is to try every width from 1 up to the area. If the width divides the area with nothing left over, the length is `area ÷ width`. Keep the pair when the width is not longer than the length.

The picture below runs this on 12. Watch the bracket between the width and its length.

<figure data-figure="every-width"></figure>

A wider width always has a shorter length. So each pair we keep is closer than the one before, and the last one kept is the answer.

The method is correct, because no width is skipped. But it takes one try for each number up to the area. That is O(area) time and O(1) space. At the limit it means 10 million tries, and here every width after 3 was wasted.

## Widest first

We want the widest width that is allowed. So start with the widest one and stop at the first that works.

How wide can a width be? It is the smaller side, so width × width is at most the area. The largest width with that property is the square root of the area, rounded down. We call it the root.

The picture below lists every pair for 60, where the root is 7.

<figure data-figure="pairs"></figure>

So the search starts at the root and moves down by one until a width divides the area. The next picture runs this on 1000, where the root is 31. Watch how few widths are tried.

<figure data-figure="widest-first"></figure>

Seven tries give `[40, 25]`. The first way needs a thousand.

### Why the first hit is the answer

Call the first width that divides the area the hit. Any width above the root is longer than its length. Every width between the root and the hit was tried, and left a remainder. Any width below the hit has a longer length, so its gap is larger. Nothing better is left.

The search always ends, because 1 divides every area. Three near-misses break a part of this:

- **Trying only two widths.** For 1000, both 31 and 30 leave a remainder. The hit is five more down, at 25.
- **Rounding the root up.** For 56 that starts at 8, which divides 56. The pair would be length 7 and width 8, with the sides the wrong way round.
- **Rounding the length up.** For 41, the root 6 with a length of 7 makes 42, not 41. Only a remainder of zero gives the exact area.

### Cost

A square area such as 16 is the best case: the root is 4, and it divides at once. A prime area is the worst, because only 1 and the area itself divide it. For 41 the search goes from 6 all the way down to 1.

So there are at most about √area tries: O(√area) time. At the limit that is about 3,162 tries, not 10 million. Only a few numbers are stored, so it is O(1) space.
