## Walk with a stack and record dead ends

The next ticket is easy to choose: fly to the airport that comes first alphabetically. The hard part is that this ticket may lead somewhere you can't leave.

### The walk that strands tickets

Start with that simple rule. From each airport, fly the unused ticket whose destination is first alphabetically. Stop when there is none.

The picture below runs it on the fourth example. Watch what is left over when the walk stops.

<figure data-figure="stranded"></figure>

`BOS` comes before `SEA`, so the walk flies there and never gets back. One fix is to undo the last flights and try other orders. But the number of orders explodes when airports have many tickets, and there can be 300 tickets.

### A dead end is the end of the trip

Look at where the walk got stuck. A trip that passes through an airport uses one ticket in and one ticket out. So every airport has a ticket out for each ticket in, except the last stop.

That means a walk can get stuck in only one place: the trip's last stop. The dead end is not a mistake. It tells us the last airport, so we write the trip from its end.

Keep the path in a stack, a list where you add and remove at the same end. Then repeat one step:

- If the airport on top has an unused ticket, fly the first one alphabetically and push its destination.
- If it has none, move it from the stack to the finished part of the trip.

After an airport is moved, the one below it is on top again. Any ticket left there starts a detour. In the picture below, watch the gap between the two rows after `BOS` is written in. The detour through `SEA` fills it.

<figure data-figure="from-the-end"></figure>

The code appends each finished airport to a list, so the list runs from the last stop to the first. Reversing it gives the trip. This way of using every edge of a graph exactly once is called Hierholzer's algorithm.

### Why it is correct

Each airport is written in just before one that a ticket from it leads to. When there was a detour, it had to come back to where it began, so it fits into the trip at that airport. The walk ends only when every ticket is used.

It is also the first trip alphabetically. The walk always tries the smallest ticket first. A ticket is flown later than that only when it leads to no way back, and then no valid trip could fly it sooner.

Two near-misses break this:

- Stopping at the first dead end leaves tickets unused, as on `dead-end-trap`.
- Taking the largest destination first gives a valid trip, but the wrong one. On `largest-first-trap` it visits `BBB` before `AAA`.

### Cost

For E tickets, sorting takes O(E log E) time. Sort in reverse, so the smallest destination sits at the end of each airport's list and comes off in constant time. The walk then flies each ticket once and moves each stop once, which is O(E). The lists, the stack and the answer take O(E) space.
