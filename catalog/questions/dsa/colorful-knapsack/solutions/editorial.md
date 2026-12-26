## Try every pick

One stone per color looks like a small choice, but each stone taken changes the room left for every color after it.

The direct way is to try everything. Go color by color. For each color, try each stone that still fits in the room left. When every color has its stone, the room left belongs to one full pick. Keep the smallest.

The picture below does this for the first example. Watch the two orange circles.

<figure data-figure="picks"></figure>

If no stone of some color fits, that branch has no full pick, so it gives no room at all. If every branch ends that way, the answer is -1.

This never misses a pick, but the work multiplies with each color. Two stones in each of fifty colors make 2⁵⁰ picks, about 10¹⁵. The time is the product of the number of stones of each color. The space is O(m), for the calls in progress.

## Merge picks that weigh the same

The two orange picks used different stones and left the same room. If a third color followed, the search would try its stones under both, and get the same results twice.

A later color only needs to know how much weight is in the knapsack, not which stones made it. So we keep the totals, not the picks. No total we keep is over `capacity`, which is at most 10,000, so there are never many.

The picture below keeps one row of marks for each color. Watch the box for 9: two arrows land on it, and it holds one mark.

<figure data-figure="one-row-a-color"></figure>

Each row is built only from the row above it. That is how a color gives exactly one stone. If we marked new totals in the same row we were reading, a second stone of that color could be added on top of the first.

In the second example, every pick is too heavy. Watch where the last two arrows go.

<figure data-figure="too-heavy"></figure>

This is dynamic programming over the reachable totals. The shape has a name too: a grouped knapsack, with one item taken from each group.

### Why it's correct

After each color, a total is marked exactly when some pick of one stone from each color so far weighs that much. A new pick is an older pick plus one stone of the new color. The older pick's total was marked, and we add every stone to every mark, so nothing is missed. A total over `capacity` can be dropped, because every weight is at least 1 and more stones never bring it down.

In the last row, the biggest mark is the heaviest pick that fits, so it leaves the least room. A color with no stones can never be satisfied, so the code returns -1 for it.

### Two shortcuts that fail

Taking the lightest stone of each color fits whenever anything does. It can still waste room.

<figure data-figure="lightest"></figure>

Taking the heaviest stone that fits, color by color, can use up room that a later color needs.

<figure data-figure="heaviest-first"></figure>

Both choose a stone before knowing what the other colors will add.

### Cost

Each stone is added to at most `capacity` + 1 marks. So the time is O(n × capacity), about a million steps at the limits. We only need the row above and the row being filled, so the space is O(capacity).
