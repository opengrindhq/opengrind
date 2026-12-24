## Sort the replies, then add up each run

Most of the forest may be rabbits we never asked, so counting the replies is not enough. What does one reply tell us?

A rabbit that says 2 has 2 others of its colour. So its colour is exactly 3 rabbits, itself included. A rabbit that says `a` has a colour of `a + 1` rabbits.

Two rabbits with different replies can't share a colour, because their colours have different sizes. Two rabbits with the same reply can. To keep the forest small, they should share whenever there is room.

So handle each reply on its own. Sort the replies, and equal ones stand together in a run. The picture below walks the runs of the fourth example. Blue rabbits were asked. Watch the orange ones: nobody asked them, but they must exist.

<figure data-figure="runs"></figure>

### Why this is the fewest

Take `count` rabbits that all say `a`. One colour has room for only `a + 1` of them. So they need at least `count` divided by `a + 1` colours, rounded up. That many is also enough: fill one colour, then start the next. Every colour used holds all of its `a + 1` rabbits, asked or not.

### Cost

Sorting `n` replies takes O(n log n) time, and the walk after it is one pass. The sorted copy takes O(n) space.

## Count the replies, then add up each group

Sorting only put equal replies side by side so that we could count them. The sum never uses their order. A hash map, a table that finds a reply's entry in one step on average, can count them as they come.

<figure data-figure="tally"></figure>

Then each entry gives its colours at once. Divide the count by the size of a colour, `a + 1`, and round up. Multiply by the size again to get the rabbits. The picture below does this for the same example. Look for the rounding: it is where the orange rabbits come from.

<figure data-figure="round-up"></figure>

In whole-number division, `(count + size - 1) / size` rounds up. Adding `size - 1` first pushes any leftover into one more colour, and leaves an exact division unchanged.

### The traps

- **One colour per reply.** On `[1, 1, 1]`, a colour holds 2 rabbits, so the third needs another. The answer is 4, not 2.
- **Rounding down.** On `[0, 0, 5]`, the rabbit that says 5 has 5 others we never met. Rounding down drops all six and returns 2, not 8.
- **Using the reply as the size.** The rabbit doesn't count itself, so the size is one more than the reply. A reply of 0 would even divide by zero.

### Cost

One pass counts the replies, and one pass reads the table. That is O(n) time on average. The table has one entry for each different reply, so it takes O(n) space at most.
