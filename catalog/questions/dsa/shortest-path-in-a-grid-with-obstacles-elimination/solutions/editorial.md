## Search cells with every removal count

The shortest route may go around an obstacle or straight through it. Going through costs a removal, and you may need that removal later.

With no removals, the standard way is breadth-first search. Keep a queue, a line where cells join at the back and leave from the front. Take the front cell off, and let each new neighbour join with one more step. Cells then come off in order of their steps, so the first arrival at a cell takes the fewest steps.

It is tempting to add a count of removals and keep the rest: visit each cell once, at its first arrival. The picture below tries that on the fourth example, with one removal. Watch the cell marked X.

<figure data-figure="one-visit"></figure>

Two routes reach X in 2 steps. The first has spent its removal, and the second still has it. Only the second can finish, and the search threw it away. So it returned -1, but the answer is 4.

A cell alone doesn't say enough. **Where you can go next depends on the cell and on how many removals you have used.** So treat the pair as the thing to visit. The pair is called a state.

Picture one copy of the grid for each removal count. Stepping onto an empty cell stays in the same copy. Stepping onto an obstacle moves to the next copy, and there is no copy after `k`. The picture below runs this on the same grid. Watch X again: it joins once in each copy.

<figure data-figure="two-grids"></figure>

### Why it's correct

Every step in the copies is a legal step in the grid, with its removal counted, and the other way round. Each step costs 1, so breadth-first search still meets states in order of their steps. The first time the end comes off the queue, in any copy, its steps are the fewest. If the queue runs empty first, every state in reach has been tried, and the answer is -1.

### Cost

There are `m × n` cells and `k + 1` counts for each. Every state joins the queue at most once and looks at four neighbours. So time and space are both O(m × n × k). On a 40 by 40 grid `k` can be 1,600, which allows more than 2.5 million states.

## Search cells with removals capped at m + n - 3

Most of a budget that large is useless. Look at a route that only goes down and right. It takes `m + n - 2` steps, and no route can take fewer. It has `m + n - 3` cells between the two corners.

**So `m + n - 3` removals pay for that route, even if every cell on it is an obstacle.** A bigger budget can't find anything shorter. In the picture below, all three cells between the corners are obstacles, and the budget is 9.

<figure data-figure="cap"></figure>

Set `limit` to the smaller of `k` and `m + n - 3`, and run the same search with `limit` in place of `k`. A smaller `k` stays as it is, so no answer changes.

The count is now small enough to keep one flat array of marks, with `limit + 1` places for each cell. The 40 by 40 grid needs at most 124,800 marks. The first search gave the same answers, but it needed a hash set, because an array sized by `k` would be mostly unused.

### Traps

A cap one lower is wrong. On test `two-by-two-cap`, the only cells between the corners are obstacles, one on each route. A cap of `m + n - 4` allows no removal and returns -1, but the answer is 2.

In a grid of one cell, `m + n - 3` is -1. Keep `limit` at 0 or more, or the array has no place for the start. Test `single-cell` catches this.

### Cost

Each state is visited at most once, so the time is O(m × n × min(k, m + n)). The marks and the queue take the same space.
