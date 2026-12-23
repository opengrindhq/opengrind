## Sweep the grid once per minute

Rot spreads from several places at once, and each orange it reaches starts spreading it too. An orange's minute depends on which rot gets there first.

The simplest way is to act out the minutes. In each one, sweep the whole tray and collect every fresh orange with a rotten one directly above, below, left or right of it. Then rot them all together and count the minute. Stop when a sweep finds nothing to rot. If a fresh orange is still there, return -1.

The picture below runs this on the first example. Rows and columns count from zero. Under the tray is what each sweep collects before any of it rots.

<figure data-figure="sweep"></figure>

Collecting first matters. If the sweep rotted oranges as it went, the rot could run along a whole row within one minute.

This is correct, but every sweep looks at every cell again, even where nothing can change. With m rows and n columns, the rot can take about half of m × n minutes along a winding path. So the time is O((m·n)²), and the space is O(m·n) for the copy of the tray. On a 10 by 10 tray that is still fast. On a large one it isn't.

## Breadth-first search from every rotten orange at once

In any minute, only the oranges that rotted in the minute before can rot something new. So look only around those.

Start with a tempting mistake: search outward from one rotten orange and ignore the rest. The picture below does that on test `both-ends-rot`, a row with a rotten orange at each end. The minutes are right as far as the middle, then too late.

<figure data-figure="one-start"></figure>

It returns 5, but the answer is 3. Every rotten orange spreads from minute 0, so all of them must start the search together.

Keep a queue, a line where cells join at the back and leave from the front. Put every rotten orange in it with minute 0. Take the front cell off. Each fresh orange beside it rots one minute later: turn it rotten, and add it at the back with its minute. Searching outward in this order is called breadth-first search. With many starts, it is multi-source breadth-first search.

The picture below runs it on the first example. Watch the minutes in the queue: they never go down from front to back.

<figure data-figure="spread"></figure>

### Why each minute is right

The queue starts with only minute 0. Taking off a cell with minute t adds cells with minute t + 1 at the back. So every minute t cell comes off before any later one, and the first cell to reach a fresh orange is the earliest that could. The last cell to come off holds the last minute, which is the answer.

Turn an orange rotten when it joins the queue, not when it leaves. Otherwise two neighbours could each add it.

### When some orange never rots

Count the fresh oranges at the start, and take one off the count each time one rots. If the queue empties and the count isn't zero, the rot can't reach the rest. The picture below shows it on the fourth example, where one orange touches a rotten one only at a corner.

<figure data-figure="cut-off"></figure>

With no fresh oranges at the start, the count is already zero and nothing joins the queue after minute 0. The answer is 0.

### Cost

Each cell joins the queue at most once, and checks four neighbours when it leaves. So the time is O(m·n). The copy of the tray and the queue each hold at most m × n cells, so the space is O(m·n).
