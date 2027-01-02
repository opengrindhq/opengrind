## Sweep the grid until nothing improves

Many walks reach the end, and the shortest one may cross more unsafe cells than a longer one. So we count health lost, not steps.

Give every cell a number, its damage: the least health lost to stand on it. The start's damage is its own value, 0 or 1. If the last cell's damage is below `health`, at least 1 health is left, and the answer is `true`.

How do we find a cell's damage? Any walk to it comes through a neighbour. So take the lowest damage among its neighbours and add the cell's own 0 or 1.

The trouble is that the neighbours' numbers may not be right yet. The simplest fix is to keep going. Sweep over every cell, lower its number where we can, and sweep again until nothing changes.

The picture below runs this on the fourth example. Watch the bottom-left cell: its first number is too high.

<figure data-figure="sweeps"></figure>

It is correct, but it repeats itself. Most cells were right after one sweep, and we read them all twice more. On a 50 by 50 grid whose only safe walk winds back and forth, this code makes 590 sweeps.

A cheapest walk has fewer than m × n steps, and each sweep settles at least one more of them. So there are at most about m × n sweeps, each reading m × n cells. That is O((m × n)²) time, and O(m × n) space for the numbers.

## Search by least health lost (0-1 BFS)

A cell needs a second number only when its first came from the wrong neighbour. What if we always spread from the cell with the least damage? Then no later neighbour could offer less.

A plain queue doesn't give us that order. The picture below tries one on the same grid. Every new cell joins the back. Watch the colours: an orange cell, with damage 2, is taken while a blue one, with damage 1, still waits.

<figure data-figure="plain-queue"></figure>

It gives the end damage 3 and returns `false`, but the answer is `true`.

Now look at what one step can add. Say the waiting cell with the least damage has d, and we take it:

- **A safe neighbour has damage d.** Nothing waiting has less, so it joins the front.
- **An unsafe neighbour has damage d + 1.** Nothing waiting has more, so it joins the back.

The line stays in order of damage, and we never have to sort it. A line that can grow at both ends is a double-ended queue, or deque. This search is called 0-1 BFS: a breadth-first search where each step costs 0 or 1.

The picture below runs it on the same grid. In the line, blue always stands in front of orange.

<figure data-figure="safe-first"></figure>

### Why it's correct

The line never holds more than two amounts of damage, d and d + 1, with the lower one in front. So cells come off from least damage to most.

Every way into a cell adds the same amount, the cell's own value. The first neighbour to reach it has the least damage, because it came off first. So the first number a cell gets is its final one.

Three near-misses:

- A plain queue that fixes each number on arrival fails `needs-to-climb`. That test's free walk is longer than a walk through an unsafe cell, so it arrives too late.
- On `tie-trap` the walk uses up all the health. The test is "damage below health", not "at most".
- Counting the start as free fails `unsafe-start`: its first cell already takes the only health.

### Cost

Each cell joins the line once and checks up to four neighbours when it comes off. So the time is O(m × n). The numbers and the line take O(m × n) space.
