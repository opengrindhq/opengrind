## Sweep the grid once per minute

A bomb explodes when the nearest chain reaches it. But several chains can run at once, and you don't know which one gets there first.

The simplest way is to act out the minutes. In each one, sweep the whole grid and collect every active bomb. Then explode them all together, and make the inactive bombs beside them active. Stop when a sweep finds no active bomb. If an inactive bomb is still there, return -1.

The picture below runs this on the fourth example, which has two active bombs. Rows and columns count from zero.

<figure data-figure="sweep"></figure>

Collecting first matters. If the sweep exploded bombs as it found them, a chain could run along a whole row within one minute.

This is correct, but every sweep reads every cell, even where nothing happens. On a long winding chain, only one bomb explodes in each minute. A 300 by 300 grid can hold a chain of 45,150 bombs, so the sweeps would read about 4 billion cells. With R rows and C columns the time is O((R·C)²). The space is O(R·C) for the copy of the grid.

## Breadth-first search from every active bomb at once

A bomb that explodes can only set off the bombs beside it. So look only there, and never sweep the grid again.

Keep a queue, a line where bombs join at the back and leave from the front. It holds the active bombs, each with the minute it will explode. Take the front bomb off: it explodes. Each inactive bomb beside it joins the back, with a minute one later.

Which bombs start in the queue? A tempting mistake is to start from one active bomb and let the search find the others. The picture below does that. Watch the minutes go wrong once the chain passes the middle.

<figure data-figure="one-start"></figure>

It returns 5, but the answer is 3. Every active bomb explodes in minute 1, so all of them must be in the queue at the start.

The picture below does it right. Watch the list of exploded bombs under the queue: its minutes never go down.

<figure data-figure="spread"></figure>

Searching outward in this order is called breadth-first search. With many starts, it is multi-source breadth-first search.

### Why each minute is right

At the start, every bomb in the queue has minute 1. A bomb with minute `m` only adds bombs with minute `m + 1`, and they go to the back. So bombs always leave in order of minute.

That means the first chain to reach a bomb is the earliest one that could. It also means the last bomb to leave has the largest minute, which is the answer.

Mark a bomb as seen when it joins the queue, not when it leaves. Otherwise two neighbours could both add it, and it would be counted twice.

### When a bomb is never reached

The queue can run out while a bomb is still inactive. The picture below shows it on the test `lone-bomb-trap`, with a version that forgets to check.

<figure data-figure="left-over"></figure>

So count all the bombs at the start, and count each one that explodes. If the two counts differ at the end, return -1. If there are no bombs at all, return 0 before the search begins.

### Cost

Each bomb joins the queue at most once, and looks at four neighbours when it leaves. Finding the active bombs reads each cell once. So the time is O(R·C). The queue and the grid of seen cells hold at most R × C entries each, so the space is O(R·C).
