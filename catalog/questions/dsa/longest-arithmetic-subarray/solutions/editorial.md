## Stretch from each start

Checking one part is easy: compare its neighbours and see if the difference ever changes. But a long array has billions of parts, and the longest good one could begin anywhere.

So try every start. Call the difference between two neighbours the step. The first two values set the step, and the end then moves right while the next step matches. We call a part whose steps all match a streak.

At the first value that breaks the step, stop. Any longer part from this start holds the same break.

The picture below walks the fourth example, one start at a time. The grid has a cell for every part: row is the start, column is the end. Each start fills one row.

<figure data-figure="stretch"></figure>

No start is skipped, so the longest streak is always found. The trouble is repeated work. Starts 2, 3 and 4 all walk to the same 6, and all stop at the same 2.

When 100,000 values all share one step, every start walks to the end of the array. That is about 5 billion comparisons. The time is O(n²) and the space is O(1).

## Track the current streak

Now read the grid by column. Fix where a part ends, and ask for the longest streak that ends there. Call its length `run`.

When the next value arrives, compare the new step with the one before it.

- **The step is the same.** The longest streak that ended one value ago takes in the new value. So `run` grows by 1.
- **The step has changed.** Any part of three or more values that ends here holds both steps, so it is not a streak. The last two values still are one, so `run` becomes 2.

Either way, one comparison settles the whole column. The start of the array is never read again.

In the picture below, watch the 8 arrive. It crosses out every start but the last, and `run` drops to 2, not to 1. The 9 ended the old streak, and it also begins the new one.

<figure data-figure="ending-here"></figure>

The answer is the largest `run` seen, kept in `best`. Here `run` is 3, 2, 3, 4, 2, so `best` is 4. Finding it in one walk like this is called a single pass, or a linear scan.

### Why nothing is missed

The longest streak ends at some value. When the walk reaches that value, `run` is its length, and `best` records it.

Shorter streaks that end at the same value, the blue cells, don't need their own count. When the step holds, they all grow together, so they stay behind the longest one. When the step changes, they all end together.

### The trap

The easy mistake is to restart `run` at 1 when the step changes. On `nums = [1, 2, 4, 6]` the steps are 1, 2, 2. The streak 2, 4, 6 has 3 values, but the restart at 1 leaves the 2 out, so the code returns 2.

### Cost

Each value from the third on takes one subtraction and two comparisons, so the time is O(n). Only the step and two lengths are stored, so the space is O(1).
