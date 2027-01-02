## Search outward from each house

Without the extra street, the distance between two houses is the gap between their numbers. The extra street shortens some pairs and leaves others alone. We need a way to tell which.

One way needs no insight about the row at all. The houses and streets form a graph, and every street costs one step. So search outward from one house: first the houses one step away, then those two steps away, and so on. This is breadth-first search.

Keep a line of the houses reached so far. Take the next house in the line, and add each neighbour that has no number of steps yet. A nearer house always joins before a further one, so the first visit to a house is by its fewest steps.

The picture below does this on the second example, once from each house. Watch the numbers under the houses, and the counts at the bottom.

<figure data-figure="search"></figure>

Each house reached adds 1 to one count, not 2. The pair of houses 1 and 4 is found from house 1 and again from house 4, so both orders are already there.

There are only `n` streets, so one search takes O(n) time. With `n` searches, that is O(n²) time. The line and the steps take O(n) space. For 100 houses this is fast. But it needs a graph and a line, and the row lets us skip both.

## Measure each pair with a formula

A shortest trip never crosses the extra street twice: that would only bring us back to the end we left. So it crosses it once or not at all.

That leaves three trips between `a` and `b`. Take five houses with `x = 4` and `y = 1`, and measure from house 1 to house 5. The picture below draws the three trips.

<figure data-figure="trips"></figure>

- **Walk the row:** `b - a` steps.
- **Reach `x` first:** `|a - x|` steps, 1 to cross, then `|y - b|`.
- **Reach `y` first:** `|a - y|` steps, 1 to cross, then `|x - b|`.

The distance is the smallest of the three. Each pair now takes three short sums and no search.

The next picture measures every pair on the same street. Each step works out the three sums, tints the smallest, and adds 2 to its count. It adds 2 because the loop takes `b` after `a`, so it meets each pair once.

<figure data-figure="measure"></figure>

Only two pairs get shorter here, 1 with 4 and 1 with 5. Three more tie, and a tie changes nothing.

### Why both ways over the street matter

It is tempting to try only the trip that reaches `x` first. That works when `x` is the lower house. Here `x` is the higher one, so that trip walks up to house 4 and comes straight back, 8 steps. That leaves walking, 4 steps, when the answer is 2. Trying both ways means we never ask which end is lower.

When `x` and `y` are the same house, both trips cost at least one step more than walking. So walking wins, and no special case is needed.

### Cost

There are `n × (n - 1) / 2` pairs, each with constant work, so this is O(n²) time. For 100 houses that is 4,950 pairs. The counts take O(n) space, and nothing else grows with `n`.
