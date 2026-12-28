## Search outward, then sort

Ranking the items is easy once you know how far away each one is. Finding those distances is the hard part, because walls force you to walk around them.

You can't read a distance off the positions. In test `detour`, one item is two columns from the start, but it takes six steps to reach.

The simplest safe way is a separate search for each item: walk outward from the start until you find it. Each search can touch every cell. With 100,000 cells, and an item in most of them, that is about 10 billion steps.

### One walk is enough

All those searches begin at the same cell and cover the same ground. So walk outward once, and note every item on the way.

Visit the cells in order of distance: the start, then every cell one step away, then two, and so on. A queue does this. It is a line where cells join at the back and leave from the front. This order is called breadth-first search.

Take the front cell off the queue. If its price is in range, note four numbers: its steps, price, row and column. Then give each neighbour that is not a wall and has no number yet one more step, and add it to the back.

The picture below walks the first example. Watch the item in the middle: the cell below it already has a number, so it doesn't join the queue twice.

<figure data-figure="outward"></figure>

### Let the sort apply the rules

It is tempting to sort by steps and price, and trust the walk for the rest. After all, cells come off the queue in order of steps. But among cells with equal steps, the order depends on which direction the code tries first.

The picture below does that on the third example. Watch the two items that cost 4 and are both two steps away.

<figure data-figure="two-rules"></figure>

The tied pair came out in the wrong order, and `k` cut off the one we needed. So sort on all four numbers, in the order of the rules. A sort of such lists compares the first numbers, and looks at the next ones only on a tie. That is exactly how the question ranks items. The picture below shows the sorted list and what is taken from it.

<figure data-figure="four-rules"></figure>

### Why it is correct

Taking off a cell with `d` steps only adds cells with `d + 1`, and they join at the back. So cells come off in order of steps, and the first number a cell gets is its smallest.

The walk reaches every cell that has a path from the start, so no item is missed. An item behind walls never joins the queue. No two items share a row and a column, so the four numbers always settle the order.

### Traps

Items are not walls. In test `column-run`, the second item sits behind the first, so you must walk through one to reach the other.

Give a cell its number when it joins the queue, not when it leaves. In test `all-equal-prices`, two neighbours would both add the same cell, and its item would be listed twice.

There may be fewer than `k` items. In the fourth example `k` is 4 but only two items are in range, so return both.

### Cost

Each cell joins the queue at most once and checks four neighbours, which is O(m × n) work. Every cell can hold an item, so the sort handles up to m × n of them. That gives O(m × n × log(m × n)) time in total. The distances, the queue and the list take O(m × n) space.
