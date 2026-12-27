## Look back at every earlier transaction

An ID can come back many times. A repeat only counts if the earlier use is recent, and we don't know where that use sits.

The simplest way is to look back at everything. Take each transaction in order and compare it with every one before it. If the IDs match and the times are at most 10 minutes apart, return that ID.

The picture below walks the fourth example. The grid has a cell for every pair, with the earlier transaction as the row and the later one as the column. Each step settles one cell.

<figure data-figure="look-back"></figure>

It is correct, because it checks every pair, one later transaction at a time. So the first pair that passes belongs to the first repeat. But 100,000 transactions make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow. We need to settle a whole column at once.

## Remember when each ID last appeared

Stand on the 701 at minute 36. It was used before at minutes 12 and 27. Which one should we check?

Check 27. Times never go down, so the latest use is the closest one. If it is more than 10 minutes back, every older use is at least as far back. If it is close enough, we have the answer. Either way, the older uses don't matter.

So we need one fact for each ID: the minute of its latest use. A hash map, a table that finds a value by its key, gives us that in one lookup. For each transaction:

1. Look up its ID in the map.
2. If the stored minute is at most 10 minutes back, return this ID.
3. Otherwise store this minute for the ID, over any older one.

The picture below runs this on the same example. Watch the grid: each lookup without a match crosses out a whole column. Then watch the map when 701 comes back at minute 27.

<figure data-figure="latest-use"></figure>

### Why it never misses

When a transaction is checked, the map holds the closest earlier use of its ID. If that one fails, no other can pass. We go in order and stop at the first pass, so the ID we return is the first repeat.

Step 3 must replace the old minute. The version below keeps the first use instead, and misses the answer.

<figure data-figure="first-use"></figure>

The test with ID 5 at minutes 0, 15 and 20 catches the same mistake. The last two are 5 minutes apart, but this version returns `NONE`.

The order matters too: check first, then store. If you store first, each transaction finds itself, 0 minutes back. On the third example that returns 9, but the answer is 4.

### Cost

Each transaction does one lookup and at most one store. Both take constant time on average, so this is O(n) time. The map holds one entry for each different ID, so it is O(n) space at worst.
