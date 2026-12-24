## Keep every point in a list and scan it for the other corners

A square needs three stored points, and there may be thousands to pick from. Trying every group of three is hopeless.

But one stored point settles the rest. Take the corner across from the query, the one that shares no side with it. If the query is `(3, 3)` and that corner is `(5, 5)`, the other two must be `(5, 3)` and `(3, 5)`. There is no choice left.

Which points can be that corner? A square is as wide as it is high. So the point must be as far to the side of the query as it is up or down, and not at the query itself.

So keep every added point in a list. For a query, try each entry as the corner across. If it fits, read the whole list for each of the other two corners. The copies found multiply: any copy of one goes with any copy of the other.

The picture below runs the count of the fourth example. Watch the brace: each one is two more reads of the list.

<figure data-figure="scan"></figure>

The answer is right, but the second copy of `(5, 5)` repeats all the work of the first. With many copies, nearly every entry may need two reads. One count takes O(n²) time for n stored points, and the list takes O(n) space. That is too slow for 1,500 queries on 1,500 points.

## Count each distinct point, and check only the points across from the query

All we ever ask about a corner is how many copies of it are stored. So keep that number, and no list has to be read.

Store a hash map from each distinct point to its number of copies. A hash map finds the value kept for a key in about one step. Adding a point adds one to its count.

For a query, try each distinct point once as the corner across. If it fits, look up the other two corners. The number of squares is:

`copies of the corner across × copies of the second corner × copies of the third`

A corner that isn't stored has 0 copies, so the product is 0 on its own.

The picture below runs the same query. Watch the two blue rows: they are the only entries a square needs looked up.

<figure data-figure="counts"></figure>

### Why it is correct

Every square with the query as a corner has exactly one corner across from it. We try each stored place as that corner once. So no square is missed, and none is counted twice. The product counts each way to pick one copy of every corner.

### The traps

- **Copies.** On the test `duplicates-corners`, the corner `(0, 0)` is stored twice, so the answer is 2. A set keeps it once and returns 1.
- **No area.** On `trap-query-on-point`, the query is a stored point. It is 0 to the side and 0 up, which are equal. Without the check that the side is above zero, the code finds 8 squares there. The answer is 0.
- **Turned squares.** On `typical-rotated-diamond`, four points make a square standing on its tip. Its sides aren't parallel to the axes, so it never counts.

### Cost

An `add` changes one count, so it takes O(1) time on average. A `count` tries each of the d distinct points once, with at most two lookups each. That is O(d) time on average. The map takes O(d) space.

With 3,000 calls, the most work is about 1,500 queries on 1,500 points: 2.25 million steps.
