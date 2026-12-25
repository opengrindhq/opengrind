## Search spots by rounds, remembering the last jump

A jump backward can be the only way home, and it isn't always allowed. What the bug may do next depends on how it got where it is.

The plain way is to try every sequence of jumps. Most moments offer two choices, so the number of sequences grows very fast with the number of jumps. We can't list them all, and many of them stand on the same spot again.

Every jump costs one, so breadth-first search fits. It keeps a queue, a line where new arrivals join at the back and leave from the front. Spots leave in order of jumps, so the first arrival at a spot uses the fewest.

The usual version takes each spot once. The picture below tries that on `forbidden = [8, 9]`, `a = 3`, `b = 1`, `x = 4`. Watch the second arrival at spot 5.

<figure data-figure="once-per-spot"></figure>

It returns -1, but 0 → 3 → 2 → 5 → 4 gets home in 4 jumps. The search kept 0 → 3 → 6 → 5, which ends with a backward jump. That bug can't jump back again. The one it threw away came forward, and could.

### Two states for each spot

**Two bugs on the same spot have the same choices only if both may jump backward, or neither may.** So we remember a pair: the spot, and whether the last jump went backward. Such a pair is called a state.

From any state the bug may jump forward. From a "came forward" state it may also jump backward. The start counts as "came forward", because no backward jump came before it.

Now take each state once instead of each spot. The picture below has one row for each way of arriving. Watch spot 5 fill twice.

<figure data-figure="twice-per-spot"></figure>

### Why it's correct

Every legal route is a path through states, and every path through states is a legal route. States leave the queue in order of jumps, so the first time home is taken, no shorter route exists. A later arrival at the same state has the same choices ahead and at least as many jumps behind it. Skipping it loses nothing.

### How far up to search

The line has no end, so the search needs a limit. In the example the bug had to pass home to reach it, so stopping at home is wrong. On `overshoot-detour-trap`, stopping at 2000 returns -1, and the answer is 1003.

The limit is 6000. Home and every forbidden spot are at 2000 or lower. One forward and one backward jump add at most 4000 to that. A route that climbs higher must come down again, over spots where nothing is forbidden. So it can make a later backward jump before the climb, for the same number of jumps. Some shortest route therefore stays within 6000.

### Traps

- Two backward jumps in a row. On `back-twice-trap` that finds a route of 3 jumps, but the answer is -1.
- Checking `forbidden` only for forward jumps. On `back-onto-forbidden-trap` that returns 4, but the answer is -1.

### Cost

Let L be the limit, 6000. There are two states for each spot up to L. Each is taken at most once and tries at most two jumps, so this is O(L) time. The jump counts and the queue hold at most one entry for each state, and the forbidden spots all lie below L. That is O(L) space.
