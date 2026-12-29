## Hand out metres one at a time

Every extra metre costs a worker more than the one before. So a fast worker should take more metres, but at some point a slow worker's first metre is cheaper. It isn't clear where.

We can build the split one metre at a time. Each worker offers the second it would be done if it took one more metre. Give the next metre to the smallest offer.

The picture below does this for 5 metres and workers with times 1 and 3. Watch the blue cells: each step takes the smallest cell left in the grid.

<figure data-figure="next-metre"></figure>

Each row only rises, so a worker's next offer is the smallest cell left in its row. That makes the smallest offer the smallest cell left anywhere. Any split takes one cell for each metre, so its largest cell can't be below ours.

A heap, a structure that hands back its smallest item quickly, holds the offers. This takes O((n + height) × log n) time and O(n) space. It passes, but it needs one turn of the heap for every metre. A much taller mountain would be too slow.

## Binary search on the time limit

Suppose someone names a time limit. Then nothing has to be shared out: each worker clears as many metres as it can. The picture below sets the limit at 7 seconds. Watch the bars still under way there.

<figure data-figure="one-limit"></figure>

### Count one worker's metres

Divide the limit by the worker's time and round down. Call that its budget. Metre 1 costs one unit of the budget, metre 2 costs two, and so on.

The picture below lays out those units for the 7-second limit. Watch which rows are paid in full.

<figure data-figure="whole-metres"></figure>

The first `x` metres cost `1 + 2 + ... + x = x(x + 1) / 2` units. We want the largest `x` where that is at most `budget`. Multiply both sides by 8 and add 1, and the left side becomes a square: `(2x + 1)² <= 8 × budget + 1`. So take the square root of the right side, round down, subtract 1, and halve, rounding down again. For a budget of 7, the root of 57 rounds down to 7, and `(7 - 1) / 2` is 3 metres.

### Find the least limit

More time never puts a metre back. So if one limit is enough, every longer one is enough too. If one is too early, so is every shorter one.

The picture below shows the count at every second. Watch where the columns first reach the top of the orange band.

<figure data-figure="never-drops"></figure>

One count in the middle settles a whole side. So keep two seconds, `low` and `high`, with the answer always between them. Start `low` at 0. Start `high` where the fastest worker clears the whole mountain alone, which is always enough. Then count the metres at the middle second, `mid`.

- If `mid` is enough, no later second is the least. Move `high` onto `mid`, which may be the answer.
- If `mid` is too early, so is every earlier second. Move `low` to `mid + 1`.

Stop when `low` and `high` meet.

<figure data-figure="halve-seconds"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A second is crossed out for one of two reasons. It is too early, or a smaller second is also enough. The least second that is enough is neither, so it is never crossed out.

### Traps

Dividing the limit by the worker's time gives the budget, not the metres. In `cost-grows-trap`, the mountain is 4 metres and the times are 3 and 7. Treating every metre as equally quick returns 9. But three metres take the first worker 3 + 6 + 9 = 18 seconds, and 18 is the answer.

The answer can pass what 32 bits hold, so use 64-bit integers in C++ and Java. Their square roots are decimal and can be off by one, so the code there steps `x` down or up until it fits.

### Cost

The range is at most `min time × height × (height + 1) / 2`, about 5 × 10^15 seconds. Each check halves it, so there are at most 53 checks. A check does constant work for each of the `n` workers. That is O(n × log(min time × height²)) time. Only a few numbers are kept, so space is O(1).
