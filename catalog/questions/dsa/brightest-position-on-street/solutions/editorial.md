## Count the lamps at every first spot

It is easy to count the lamps over one spot. The hard part is that lamps can light millions of spots, and any of them could be the brightest.

We don't need to check them all. Picture walking along the street from left to right. The number of lamps lighting you goes up only where some lamp's light begins. So the smallest brightest spot is always the first lit spot of some lamp.

That leaves one spot to check for each lamp. At each one, ask every lamp whether it lights that spot, and keep the best count.

The picture below runs this on the fourth example. Watch the tinted columns: each one asks all four lamps again.

<figure data-figure="count-each"></figure>

The lamps come in any order, so a later check can find a smaller spot with the same count. That happens here: spot 1 ties with spot 3 and replaces it.

This is correct but slow. With `n` lamps it asks `n × n` questions, which is O(n²) time. For 100,000 lamps that is 10 billion. The two lists of ends take O(n) space.

## Sweep the changes in order

Two neighbouring spots usually have the same count. The slow way counts it from scratch each time. Instead, we can write down only where the count changes, then add those changes up.

Each lamp makes exactly two changes. At its first lit spot, `p - r`, there is one more lamp. At its first dark spot, `p + r + 1`, there is one fewer. The last lit spot is `p + r`, and it still counts, so the lamp is taken away one spot later.

The picture below writes these changes down, one lamp at a time. Watch spot 6, where one lamp goes dark as another lights up. The two changes there add up to 0.

<figure data-figure="write-changes"></figure>

Now go through the changes from left to right and keep a running count. The next picture does this with the same four lamps.

<figure data-figure="walk"></figure>

Seven additions replace the sixteen questions. This method is called a sweep line: a line moves across the street and stops only where something changes.

### Why nothing is missed

After adding a change, the count is the number of lamps that have begun and not yet gone dark. Those are exactly the lamps that light this spot. The count then stays the same until the next change, so no spot between them can beat it.

We visit spots from left to right and replace the answer only when the count is strictly higher. So a tie keeps the smaller spot.

### The trap: a lamp turned off too soon

It is tempting to take a lamp away at its last lit spot, `p + r`. Then two lamps that share just one spot never seem to overlap. The picture below shows this mistake on lamps at 5 and 9, each with range 2.

<figure data-figure="dark-too-soon"></figure>

The code returns 3, but both lamps light spot 7.

### Cost

There are at most `2n` changes. Putting them in order takes O(n log n) time, and adding them up takes O(n). Storing them takes O(n) space.
