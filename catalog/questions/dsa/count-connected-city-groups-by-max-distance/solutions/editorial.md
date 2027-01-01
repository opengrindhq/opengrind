## Walk through every group

A group has to pass two tests. Its cities must be connected without help from outside, and then we need its farthest two cities. Neither is clear from a list of cities alone.

The number of groups is small, though. Each city is in the group or out of it, so there are `2^n` choices. For 15 cities that is 32,768, and we can afford to try each one.

Take one group. Start at one of its cities and walk outward along the roads, but only to cities in the group. This is a breadth-first search: it reaches the nearest cities first, so it also gives each distance.

- If the walk misses a city of the group, the group is not connected. Leave it out.
- If it reaches them all, walk again from each of the other cities. The longest distance found is the spread.

The picture below tries every group of three cities. City 1 sits between the other two. Watch the group of cities 2 and 3: the road between them runs through city 1, which is not in the group.

<figure data-figure="walk-groups"></figure>

The code writes a group as the bits of one number, `mask`. Bit `city - 1` is 1 when that city is in the group. Counting from 1 up to `2^n - 1` visits every group once, except the empty one.

### Cost

One walk looks through all `n - 1` roads for each city it reaches, so it takes O(n²). A group may need `n` walks. Over all the groups that is O(2^n × n³) time. The space is O(n), for one group and one walk.

The test `star-fifteen` joins 14 cities to one, so more than 16,000 groups are connected. Walking through each of them can run past the time limit.

The waste is in the repeats. Cities 1 and 2 are in a quarter of all the groups, and we measure the distance between them again in each.

## Count roads and look up distances

Both tests can be done without walking inside a group.

### Is the group connected?

Start with the cities of the group and no roads, so each city is a piece of its own. Now put in the roads that have both ends in the group, one at a time. The roads of a tree never form a loop, so each road joins two separate pieces into one. The number of pieces drops by exactly one each time.

The picture below does this for the group of cities 1, 2, 3 and 4.

<figure data-figure="count-pieces"></figure>

So the pieces left are the cities minus the roads inside. The group is connected when that leaves one piece. Swap city 3 for city 5 and only the road between 1 and 2 lies inside, so that group is in three pieces.

This count works only because the map is a tree. On a map with a loop, a group could have a road to spare in one part and a gap in another.

### How far apart are its cities?

There is only one route between two cities. If a connected group holds both, it holds every city on that route. So the distance between them is the same inside the group as on the full map.

That means we can measure every distance once, before trying any group, with one walk from each city. The spread of a connected group is then the largest stored distance over its pairs.

The picture below runs this on the same three cities. Watch what each group needs now: one subtraction, and a look at the stored distances only if it passes.

<figure data-figure="count-roads"></figure>

### The mistake to avoid

It is tempting to measure only from one city of the group, such as the lowest-numbered one. That city may sit in the middle. In the picture, city 1 is 1 road from both others, but cities 2 and 3 are 2 apart. The test `trap-min-middle-four` catches this: it returns `[4, 2, 0]`, and the answer is `[3, 2, 1]`. Look at every pair.

### Cost

Measuring the distances takes O(n²) time. Each of the `2^n` groups then takes O(n) to count its roads and at most O(n²) to look at its pairs. That is O(2^n × n²) time, under 8 million steps for 15 cities. The stored distances take O(n²) space.
