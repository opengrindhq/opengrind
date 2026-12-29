## Match smallest boxes to the rooms

Each room has a height, but that height doesn't tell you which boxes can get there. A tall room at the back is no use to a tall box if a low room stands in front of it.

Here is a slow way that works. Take the rooms one at a time, from the back. For each one, look at every room in front of it to see which boxes can get through. Then look at every box to find the smallest unused one that fits. With `n` boxes and `m` rooms, that is O(m·(m + n)) time. For 100,000 of each, it is about 20 billion looks.

Sorting would save most of that work. But what should we sort? The picture below sorts the boxes and the room heights, then pairs them from smallest to largest. Watch what the last pair claims.

<figure data-figure="own-height"></figure>

The count is wrong because sorting threw away where each room stands. So we first need a number for each room that already includes the rooms in front of it.

### Give each room its real limit

A box that stops in a room has passed under every ceiling from the mouth to there. The lowest of those ceilings decides. So **a room's limit is the lowest height from the mouth up to and including that room**.

One pass finds every limit, because each room only needs the limit of the room before it: `low = min(low, height)`. This is called a **prefix minimum**. In the picture below, watch the blue band get lower and never rise again.

<figure data-figure="limits"></figure>

Now a box can reach a room exactly when it is no taller than the room's limit. The order of the rooms no longer matters, so it is safe to sort.

### Fill the tightest room first

Sort the limits and the boxes, both from smallest to largest. Take the rooms in that order, and ask one question of each: does the smallest box left fit?

- **It fits.** Store it and move to the next box.
- **It doesn't fit.** Every other box left is at least as tall, so none of them fits either. Leave the room empty and keep the same box.

The picture below runs this on example 4. Limits never rise as you go deeper, so the smallest ones belong to the rooms at the back. Watch the warehouse fill from the back to the mouth.

<figure data-figure="match"></figure>

### Why no box is missed

An empty room loses nothing, because no box left could go there. A stored box loses nothing either. Suppose a best plan puts a bigger box in this room. Swap it with our smallest box: the bigger one fits wherever the smaller one was going, because every later limit is at least as high. If the smaller one was staying outside, the two change places and the count is the same. If the best plan leaves this room empty, move our box into it, and the count is the same or higher.

Always taking the choice that looks best now, and never undoing it, is called a **greedy** algorithm.

The plan can also be carried out. Push the boxes in the order the picture stores them, deepest room first. No box then has to pass another.

### The traps

- **Using a room's own height.** With rooms `[4, 1, 4]` and boxes `[1, 2, 3, 4]`, that counts 3 boxes. Only 2 can be stored.
- **Skipping the box when the room is too low.** The box may still fit a later room. In example 4, box 4 doesn't fit under limit 3, but it fits under the next limit, 5.
- **Reading past the last box.** In example 4 the boxes run out while a room is left. That is why the code checks `placed < len(boxes)` first.

### Cost

Finding the limits is one pass, O(m). Sorting takes O(n log n + m log m) time, and the final walk looks at each room once. The limits and the sorted boxes take O(n + m) space.
