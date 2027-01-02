## Scan the stock list for each request

The same item can be requested many times, and every unit handed out changes the answer for later requests. So we can't answer from the starting counts alone. We have to keep the counts up to date as we go.

Copy `counts` into a list called `stock`. For each request, read the item names from the left. When a name matches and it has a unit left, lower its count by one and answer `true`. If the scan reaches the end, answer `false`.

The picture below walks the fourth example, one request per step. Watch the grid fill: each row shows the names read for one request.

<figure data-figure="scan"></figure>

It is correct, because each request sees the counts exactly as the earlier ones left them. But the scan reads the names again for every request. A name near the end costs almost a full scan, and a failed request always costs a full one.

With `n` items and `m` requests, that is O(n × m) time. For 100,000 of each, it can reach 10 billion reads. The copy of the counts takes O(n) space.

## Count units in a map

A request needs only one count: the units left of its own item. All the other names we read are wasted work.

So store the counts by name instead of by position. Give the store a name, and it gives back that item's count in one lookup. A store that finds a value by its key like this is called a hash map. Here the key is the item name.

Load every item into the map once. Then, for each request in order:

1. Look up the name. A name that isn't there counts as 0.
2. If the count is above 0, store one less and answer `true`.
3. Otherwise answer `false` and change nothing.

The picture below runs this on the same example. Compare its grid with the one before: each row now has at most one tinted cell. Watch the count for tea too. It goes from 2 to 1 to 0, so the third tea request fails.

<figure data-figure="lookup"></figure>

### Why it's correct

The count for an item always equals its starting units minus the units already handed out. It starts that way, and each success takes off exactly one. So a count above 0 means a unit really is left, and 0 means every unit is gone.

Skipping the "store one less" step breaks this. The picture below shows that mistake on one unit of ink, asked for twice. The second request for ink gets a unit that no longer exists.

<figure data-figure="never-lowered"></figure>

### Cost

Loading takes one step per item, and each request takes one lookup. A lookup takes constant time on average, so the total is O(n + m) time. The map holds one entry per item, so it takes O(n) space. The returned list is not counted.
