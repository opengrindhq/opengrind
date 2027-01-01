## Sweep the roads for each group

A road names only its own two ends. Whether two kingdoms share a group depends on a whole chain of roads, and one invaded kingdom can break it.

The simplest way grows one group at a time. Start with one surviving kingdom. Read every road, skip any with an invaded end, and pull in any survivor linked to the group.

One sweep may not be enough. A road read early can become useful only after a later road adds a kingdom. So sweep again, until a sweep adds nobody. Then the group is complete, and the next ungrouped survivor starts another.

The picture below runs this on the fourth example. Each row of the grid is one sweep.

<figure data-figure="sweep"></figure>

It is right, but look at the grid: 35 road reads for 7 roads. Every group needs at least one sweep of the whole list. With tens of thousands of groups and 100,000 roads, that is billions of reads. The time is O(n × E) for `E` roads, plus the sorting, and the space is O(n).

## Walk the surviving kingdoms

The sweeps are slow because they reread roads far from the group. If each kingdom kept a list of its own neighbours, we could follow only the roads that matter.

### Cut first

Build those lists from the roads whose two ends both survive. The picture below checks each road once. Watch the three roads at kingdom 2: none of them enters a list.

<figure data-figure="cut"></figure>

Now the invaded kingdoms need no more thought while we walk. No list leads to one.

### Then walk each group

Start at a survivor and keep a **stack**, a pile where the last kingdom put on is the first taken off. Take a kingdom off, add it to the group, and put its unmarked neighbours on. Mark each one as it goes on, so it never goes on twice. When the stack is empty, the group is complete.

<figure data-figure="walk"></figure>

This is a **depth-first search**. It reaches kingdoms in the order of the roads, not of the numbers: the first group comes out as 0, 4, 1. So each group is sorted before it is stored.

### Where each walk starts

Try every kingdom as a start, from the lowest up. Skip one that is invaded or already marked. The picture below shows that outer pass, with a whole walk inside one step.

<figure data-figure="starts"></figure>

The groups need no sorting among themselves. The first kingdom to start a group is always its smallest, because every lower survivor was already in a group.

### Why it's correct

A walk follows only surviving roads, so everything it reaches belongs to the start's group. It also follows every surviving road from each kingdom it takes, so it can't miss one. Every survivor is either reached by an earlier walk or starts its own.

The order matters: cut first, then group. Suppose we group the full map and then take out the invaded kingdoms. With roads 0–1 and 1–2 and kingdom 1 invaded, that gives `[[0, 2]]`. But 0 and 2 only met through kingdom 1, so the answer is `[[0], [2]]`.

### Cost

Each road is checked once, and each kept road is then read twice, once from each end. Each survivor goes on the stack once. That is O(n + E). Sorting the groups adds at most O(n log n), so the time is O(n log n + E).

The lists take O(n + E) space, and the marks, the stack and the groups take O(n).
