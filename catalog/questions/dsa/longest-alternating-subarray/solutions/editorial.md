## Try every start

A run can begin at any position, and nothing in the list says where the longest one begins.

So try every start. From each one, walk right while the steps are the ones due: up by 1, down by 1, up by 1, and so on. Stop at the first step that isn't. Keep the longest walk that has at least two values.

The picture below does this on the fourth example, one start at a time. The grid has a row for each start. Watch the column where each walk stops.

<figure data-figure="every-start"></figure>

It is correct, because the longest run begins somewhere and every start is tried. But look at the walks from positions 2 and 4. They stop at the same red value, and the second one reads only values the first had already read.

When one zigzag fills the whole list, every second start walks to the end. That is O(n²) time, with O(1) space. A list of 100 values is small enough for this. A list of a million would not be.

## Scan once, jumping past each run

Say we have just walked a run from its start to its end. Which starts inside it are worth trying?

- **A start on one of its higher values, before the last.** The next step goes down, and a run must begin with a step up. No run starts there.
- **A start on one of its lower values.** The steps due from there are the same steps we just checked. The walk stops at the same place, with fewer values.

So no start inside a run can beat it, and we can skip them all. Moving on past a whole run at once makes this a single scan.

Where should the scan go on? From the last value of the run, not the one after it. The step that ended the run may be a step up by 1, and then a new run begins on that last value.

The picture below runs this on the same example. Watch the grid: the rows for positions 3 and 4 are crossed out without a walk.

<figure data-figure="single-scan"></figure>

The longest run is 5, 6, 5, 6, so the answer is 4. It begins on the last value of the run before it.

### Why nothing is missed

Every position is either tried as a start, or lies inside a run we measured. The ones inside can't win, for the two reasons above. So the longest run is always walked from its own first value.

### The traps

Going on from the value after the run looks natural, because the last value has already been read. The picture below runs that version on the same list. It returns 2, because it never tries position 2 as a start.

<figure data-figure="one-past"></figure>

The first step has a direction too. On `[5, 4, 5, 4, 6]`, code that lets a run begin with a step down counts 5, 4, 5, 4 and returns 4. The answer is 3.

And when no step goes up by 1, the answer is `-1`, not 0 or 1. Start `best` at `-1`, and change it only for a run of two values or more.

### The cost

Each step between neighbours is checked at most twice: once when it ends a run, and once when the scan tries it as a first step. So the time is O(n). Only a few numbers are kept, so the space is O(1).
