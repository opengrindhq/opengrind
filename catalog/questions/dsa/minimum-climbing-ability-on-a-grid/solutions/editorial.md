## Try each ability from the start

Counting the blocked rows between the start and the end doesn't settle the answer. The climber can step sideways first and jump from a better column. In the fourth example the end is five rows straight up, yet a jump of 4 is enough from the next column.

So ask a smaller question: with one fixed ability `k`, can the climber reach the end?

Keep a queue, a first-in, first-out line, of reached cells still to look round. It starts with the start cell. Take a cell off the front and find every new cell the climber can move to from it. That is up to four steps, and a landing on any free cell up to `k` rows above. Each new cell joins the back. This is a breadth-first search.

If the search takes the end off the queue, ability `k` works. If the queue empties first, it fails, because every cell the climber can get to has been looked round.

Now try 0, then 1, then 2, and stop at the first ability that works. In the picture below, watch the blue cells. They go one row higher with each ability, until one of them is free.

<figure data-figure="each-ability"></figure>

No ability above `rows - 1` is worth trying. The grid has no room for a longer jump. If they all fail, return -1.

This is correct, but each check starts from nothing. One check looks at up to `rows` cells above each cell, so it takes O(rows² · cols) time. There can be `rows` checks, which makes O(rows³ · cols) in all. The reached cells and the queue take O(rows · cols) space.

## Binary search on the ability

A climber with a larger ability can still make every smaller jump. So if ability 4 works, 5 works too, by the same route. And if ability 2 fails, 0 and 1 fail as well.

The abilities are therefore a run of failing ones followed by a run of working ones. We want the first that works, and one check in the middle settles a whole side.

First check `rows - 1`, the longest jump there is room for. If that fails, every ability fails, so return -1.

Otherwise the answer is somewhere from `low = 0` to `high = rows - 1`. Check `mid`, halfway between them and rounded down:

- If `mid` works, the answer is `mid` or less. Set `high = mid`.
- If `mid` fails, the answer is more than `mid`. Set `low = mid + 1`.

Stop when `low` and `high` meet. The picture below lists the jumps each ability allows: every row holds all the jumps of the rows above it. Watch red grow from the left and green from the right until they touch.

<figure data-figure="halve"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

Everything below `low` has failed, and `high` always works. Each check keeps both of these true and makes the range smaller. When `low` and `high` meet, that ability works and every smaller one fails.

### Traps

**A jump of exactly `k` is allowed.** On `single-column-leap` the climber must jump 3 cells. Stopping at `k - 1` returns -1 there, and the answer is 3.

**Blocked cells don't stop a jump.** Only the landing cell must be free. Stopping at the first blocked cell returns -1 on `example-1`, where the answer is 3.

**The top of the range must be checked.** Without that first check, `low` and `high` still meet somewhere. On `example-2` the code then returns 2, and the answer is -1.

### Cost

One check takes O(rows² · cols) time, as before. The range halves each time, so there are about log(rows) checks. For 60 rows that is at most seven checks, counting the first, where trying each in turn can take sixty. The total is O(rows² · cols · log rows) time. The space is still O(rows · cols).
