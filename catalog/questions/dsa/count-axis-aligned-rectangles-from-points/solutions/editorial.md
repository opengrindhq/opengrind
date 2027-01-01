## Try every four points

Rectangles overlap and share corners, so it is hard to be sure we counted each one exactly once.

The simplest safe way is to test every group of four points. A rectangle has two corners on its left side and two on its right. So its x values come in two equal pairs, and so do its y values. No other four points pass that test, because all the points are distinct.

The picture below runs this on the third example. Sorted, the first two values must match, and so must the last two. Red marks a two that don't.

<figure data-figure="every-four"></figure>

Each group is tested once, so each rectangle is counted once. But 1,000 points make about 41 billion groups of four. That is O(n⁴) time and O(1) space, which is far too slow.

## Count the columns that share two heights

Most groups of four never had a chance. Their points aren't even in two columns.

So start from something that is already part of a rectangle: an upright side. That is two points with the same x. A rectangle is two such sides, in different columns, with the same bottom and the same top.

That means we don't have to search for rectangles. We only have to count, for each bottom and top, how many columns have both points.

Group the points by x, so each group is one column. Sort its heights and take every two of them. Each two is a side, written as (bottom, top). Keep a hash map from each side to the number of columns that have it.

The picture below does this on the fourth example. Watch the count under "10 to 30": it goes up each time another column has the same side.

<figure data-figure="shared-sides"></figure>

### From columns to rectangles

Two columns with the same side make one rectangle. Three columns make three, because any two of them will do. The picture below shows all three in the second example.

<figure data-figure="any-two"></figure>

In general, each of `k` columns can pair with the `k - 1` others. That meets every two columns twice, so there are `k × (k - 1) / 2` rectangles. This is the number of ways to choose 2 things out of `k`.

The last picture adds this up for the fourth example.

<figure data-figure="add-up"></figure>

### Why each rectangle is counted once

A rectangle has one bottom, one top and two columns. So it belongs to one entry of the map, and to one choice of two columns within it. Nothing is missed, because every two points in a column were recorded.

Two slips break this:

- **Adding 1 for each shared side.** Five columns with heights 0 and 10 make 10 rectangles, not 1. The test `five-columns-shared` catches it.
- **Not sorting the heights.** One column may then record (4, 2) and another (2, 4). They are the same side, but the map keeps them apart. The test `reordered-square` catches it.

### Cost

A column with `m` points has `m × (m - 1) / 2` sides. The worst case is all the points in one column: 1,000 points give 499,500 sides. So the time is O(n²), and so is the space, since each side may need its own entry. When the points are spread over many columns, both are much smaller.

There is another O(n²) way. Take every two points as opposite corners, and look up the other two corners in a hash set. Each rectangle is then found twice, once for each diagonal, so halve the count. It needs only O(n) space, but it always tries every two points, however they are spread.
