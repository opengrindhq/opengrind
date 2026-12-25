## Recount after every query

Painting a ball puts a color on it, but it can also wipe a color out. A color stops counting only when its last ball is painted over.

The simplest way avoids that problem. Keep the color of every painted ball. After each query, read all of them again and count the different colors.

The picture below runs the third example, `queries = [[4, 9], [3, 9], [4, 7], [3, 3]]`. Each grid row holds the colors read after one query.

<figure data-figure="recount"></figure>

It is correct, because the count comes from the balls as they are at that moment. The cost is the rereading. With 100,000 queries on different balls, that is about 5 billion reads. So the time is O(n²) for n queries. The space is O(n), one color per painted ball.

## Update only what a query changes

One query paints one ball. That ball leaves at most one color and joins one color. Every other color keeps its balls, so there is no reason to read them again.

So keep a count for each color: how many balls wear it now. For each query:

1. Look up the color the ball wears. If it has one, lower that color's count by one.
2. If that count reaches zero, remove the color's entry.
3. Write down the ball's new color and raise that color's count by one.
4. The answer is the number of entries.

Watch color 9 in the picture below. It loses a ball twice. The first time its entry stays, and the second time it goes.

<figure data-figure="two-counts"></figure>

The second example has three cases the first run doesn't. A ball is painted with the color it already wears. The answer falls. A color goes away and comes back.

<figure data-figure="same-and-back"></figure>

Both the ball colors and the counts live in hash maps, which find an entry by its key in constant time on average. The counts are often called a frequency map.

### Why it is correct

After every query, a color has an entry exactly when some ball wears it. A new color gets its entry when its first ball joins. The entry goes when its last ball leaves. So the number of entries is the number of different colors on the balls.

### Two near misses

The first lowers the count but forgets step 2. The picture below runs it on the third example again. In the last step, color 9 has no ball but still has an entry, so the code answers 3 when the balls wear 2 colors.

<figure data-figure="empty-entry"></figure>

The second never counts balls at all. It keeps a set of every color ever painted. A set like that only grows, so it also answers 3 there. The shortest test that breaks it is `[[0, 1], [0, 2]]`: one ball can't wear two colors.

### Cost

Each query does a few map lookups and changes at most two counts. That is constant time on average, so all n queries take O(n) time.

The maps hold only painted balls and the colors they wear, so the space is O(n). `limit` can be a billion. A list with a place for every ball would waste most of that space, and the maps never need it.
