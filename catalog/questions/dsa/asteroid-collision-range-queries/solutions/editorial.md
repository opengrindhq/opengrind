## Scan again after every collision

One collision is easy to settle. The hard part is that it changes who is next to whom, so it can set up another one.

It also matters which asteroids exist. An asteroid destroyed in one query may survive in the next, because the one that hit it is outside the range. So each query has to be played out on its own.

The direct way is to copy the range and scan it from the left. Stop at the first right-mover with a left-mover right after it. Remove the smaller one, or both if they are equal, and scan again. When a scan finds no such pair, count what is left.

The picture below does this for both queries of the third example. Watch how often a scan starts over from the left end.

<figure data-figure="rescan"></figure>

This is correct, because every collision is played out. But a scan may remove only one asteroid. A range of `n` asteroids can need `n` scans of up to `n` steps, and there are `q` queries. That is O(q × n²) time. At the largest sizes it can reach a billion steps. The copy of the range takes O(n) space.

## Sweep each range with a stack

Most of each scan reads asteroids that haven't changed. So bring them in one at a time, from the left, and keep the survivors so far. Where can a new asteroid collide?

Only at the right end of the survivors. If it moves right, every survivor is on its left and can't catch it. If it moves left, it must get past the nearest survivor before it can reach the next.

So each asteroid follows these rules:

1. If it moves right, it joins the survivors.
2. If it moves left and the last survivor moves right, they collide. A smaller survivor is removed, and the new asteroid faces the next one.
3. If the two are the same size, both are gone.
4. If the survivor is bigger, only the new asteroid is gone.
5. If no right-mover is left at the end to stop it, it joins.

A list where you add and remove only at one end is called a stack, and that end is its top. Each query starts with an empty one, and its answer is how many asteroids the stack holds at the end.

The picture below runs both queries. Compare the two rows of the grid. The `-4` is destroyed in the first query, where the `5` stops it. The second query has no `5`, so the `-4` survives.

<figure data-figure="sweep"></figure>

### Why nothing is missed

A left-mover joins only when no right-mover is left among the survivors. So they are always some left-movers, then some right-movers, and no two of those can collide.

That is also why the loop can stop at a left-mover on top: everything under it moves left too.

### Three easy mistakes

**Playing out the whole row once.** It is tempting to do that and then count the survivors inside each range. In the third example only the `5` survives the whole row, so this answers 0 for the second query. The right answer is 2.

**Letting a tie spare the new asteroid.** In `[4, -4, 7, -2]`, the `4` and the `-4` destroy each other, and only the `7` is left. Code that only removes the `4` counts 2.

**Carrying survivors into the next query.** Make the empty stack inside the loop over queries, not before it.

### Cost

Within one query, every collision destroys at least one asteroid, and a destroyed one never comes back. So a range of `n` asteroids has fewer than `n` collisions, and one query takes O(n) time. All `q` queries take O(q × n), about a million asteroids at the largest sizes. The stack holds at most one range, so it takes O(n) space, besides the answers.
