## Each day, scan for the soonest-ending event

Many events may want the same day, and only one can have it. The hard part is choosing which one, without shutting out an event that had nowhere else to go.

So go through the days in order. On each day, look at the events that are open and still waiting. Attend the one that ends soonest, because the others can wait at least as long.

The picture below runs this on the fourth example, one day at a time. Watch `[1, 5]`: it is open from day 1, but it waits until day 4, when nothing more urgent is left.

<figure data-figure="day-scan"></figure>

The answer is right, but every day looks at every event again. With `n` events and a last day `D`, that is O(D × n) time. For 100,000 events over 100,000 days, it means 10 billion checks. The marks for attended events take O(n) space.

The repeated search is the slow part. A min-heap, which hands back its smallest item quickly, could keep the open events by last day. We can also avoid the search with one sort.

## Sort by end day, take the first free day

Settle the events one at a time instead of the days. Sort them by last day, and give each one the first free day in its range. If its range has no free day, leave it out.

### Why the soonest end goes first

Look at the event that ends soonest. Take any plan that gives it a later day than its first free one, because an event that ends later sits there. The picture below swaps the two.

<figure data-figure="swap"></figure>

The swap always works, because the event that ends later can use every later day the other one could. So some best plan gives the event that ends soonest its first free day. Settle it, then use the same argument on the rest. A choice that is safe at every step like this is called greedy.

Now watch the whole walk. In each row, look for the first blue cell without a cross.

<figure data-figure="walk"></figure>

`[1, 3]` is the only one left out. Four events had to share days 1 to 3, so one had to go.

### Finding the free day quickly

Stepping right one day at a time is slow when a long stretch is taken. So each taken day keeps an arrow to the day to try next. A lookup follows the arrows to a day without one.

After a lookup, every taken day it passed points straight at the day it reached. Watch `[1, 3]` pass three taken days. The next event, `[1, 5]`, then needs a single jump.

<figure data-figure="jumps"></figure>

This is a union-find, also called a disjoint set, with path compression. In the code, `next_free` maps each taken day to the next one to try.

### The order that fails

Sorting by start day looks just as natural. The picture below tries it on the same six events.

<figure data-figure="by-start"></figure>

It attends 4 events instead of 5. `[1, 5]` took day 1, the only day `[1, 1]` had. The start says when an event may begin, but the end says how long it can wait.

The other trap is to try only the start day. Three events that all run from day 1 to day 2 can fill two days. Trying only day 1 attends just one of them.

### Cost

Sorting takes O(n log n) time. The arrow lookups add no more than that in total, because each long lookup shortens the ones after it. So the time is O(n log n), however far apart the days are. The sorted copy and the arrows take O(n) space.
