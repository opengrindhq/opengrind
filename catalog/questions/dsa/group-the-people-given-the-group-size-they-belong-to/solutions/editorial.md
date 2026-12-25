## Scan forward for matching people

Each person tells us how big their group must be, but not who is in it. And several groups can have the same size, so the sizes alone don't say where one group ends and the next begins.

Start with what is certain. Two people can share a group only if they asked for the same size. So take the first person without a group and open one for them. Then look ahead for others without a group who asked for that size. Stop when the group is full, and move on to the next person without a group.

The picture below does this on the last example. The grid has a row and a column for each person, and each step fills one row. Watch the crosses: each is a person looked at and passed over.

<figure data-figure="scan-ahead"></figure>

Looking only ahead is enough. Every earlier person already has a full group by the time we get to this one.

There are at most `n` scans, and each looks at up to `n` people, so the time is within O(n²). Marking who is placed takes O(n) space. With at most 500 people this is fast enough. But a person can be passed over by scan after scan, one for each different size that is looking.

## Keep a pile for each size

People who ask for the same size can swap places without breaking anything. So it never matters which of them share a group, only how many are together.

That removes the search. Keep one pile for each size, holding the people who wait for a group of that size. Put each person on their pile as they come. When a pile reaches its size, everyone on it has what they asked for. Record the pile as a group and start a new, empty one.

The picture below runs this on the same example. Blue people are waiting and green ones have a group. Watch the pile for 2: it fills at person 4, starts again empty, and fills once more at person 7.

<figure data-figure="fill-piles"></figure>

Finding a person's pile must be quick. A hash map from size to pile does it in constant time. An array with one slot for each size works too, because no size is above `n`. Sorting people this way by a value they share is called bucketing.

### Why it's correct

Every group we record has exactly the size its members asked for, because a pile only holds people who asked for that size. Could someone be left waiting at the end? No. A valid split exists, so the number of people asking for size `s` is a multiple of `s`. The last of them always fills the pile.

### What goes wrong

- **One group for each size.** On `[3, 3, 3, 3, 3, 3]` this puts all six people in one group. They need two groups of three, so a pile must close when it is full.
- **Only one open group.** On `[2, 1, 2]` person 1 arrives while person 0 still waits. A single open group forgets person 0. Each size needs its own pile.
- **Not starting a new pile.** On `[2, 2, 2, 2, 2, 2]` the recorded group keeps growing if the same list is used again. Clearing that list in place is no better in Python, Java or JavaScript, where it empties the recorded group too.

### Cost

Each person joins one pile and leaves it once, so the time is O(n). The piles and the groups hold each person once, so the space is O(n).
