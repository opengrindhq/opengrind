## Search from each empty room

Every room has a nearest gate, but you don't know which gate it is. Walls make it harder: a gate two cells away may be a long walk.

The simplest way is to search from each room in turn. Check the cells one step away, then two steps away, and so on, never stepping onto a wall. Stop at the first gate. Its distance is the answer, because every nearer cell was checked first. If the search runs out of cells and finds no gate, the room keeps its value.

The picture below does this on the second example, one cell per step. Rows and columns count from zero. Watch which cells each search reaches.

<figure data-figure="each-room"></figure>

This is correct, but each search forgets what the last one learned. Here the last two searches reach the same three cells.

A grid can have m × n rooms, and one search can cover all m × n cells. So the time is O((m·n)²). On a 250 by 250 grid that can mean billions of checks. Only one search is held at a time, so the space is O(m·n).

## One breadth-first search from all gates

Turn the search around. The gates already know their distance, 0, so let the numbers spread out from them.

The order they spread in matters. Suppose we leave a gate and follow one path as far as it goes, numbering each room as we enter it. That is a depth-first walk. The picture below does it on test `single-gate-open`, which has one gate and no walls.

<figure data-figure="long-way"></figure>

The room right beside the gate gets 3, because the walk came to it the long way round. We need every room at distance 1 numbered first, then every room at distance 2, and so on.

A queue gives that order. It is a line where cells join at the back and leave from the front. Put every gate in it at distance 0. Take the front cell off. Each neighbouring room that has no distance yet is one step further. Give it one more and add it at the back. Searching in this order is called breadth-first search. With many starts, it is multi-source breadth-first search.

The picture below runs it on the first example. Watch the colours in the queue: orange, blue, pink, then green, never mixed.

<figure data-figure="spread"></figure>

### Why the first number is the right one

The queue starts with only gates. Taking off a cell at distance d adds cells at distance d + 1 to the back. So cells leave the queue in order of distance.

The first cell to reach a room is therefore as close to a gate as any neighbour that room has. A later one can match its number, but never beat it. That is why a room is never changed once it has a number.

All the gates must be in the queue before the search begins. A full search from the first gate alone would give some rooms a number that is too big, because a second gate is closer.

### When no gate can reach a room

The search only visits rooms it can walk to. The picture below goes back to the second example, where walls shut one room in.

<figure data-figure="cut-off"></figure>

That room never joins the queue, so it keeps 2147483647 with no extra code. With no gate at all, the queue starts empty and nothing changes.

### Cost

Each cell joins the queue at most once, and checks four neighbours when it leaves. So the time is O(m·n). The distances go into the grid itself, but the queue can hold up to m × n cells, so the space is O(m·n).
