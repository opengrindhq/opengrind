## Try every route

Finding an exit is easy: keep walking until you reach the border. The hard part is knowing that no other exit is nearer.

The simplest way to be sure is to try every route. Start with a route that holds only the entrance. Take a waiting route and look at its last cell. If that cell is an exit, compare its steps with the best so far. If not, make a longer route for each open neighbour that is not already on it.

The picture below does this on the fourth example. Watch how the same cells come up again on different routes.

<figure data-figure="every-route"></figure>

This is correct, because a shortest route never uses a cell twice, so it is one of the routes we try. But this maze has only seven open cells, and we took 12 routes off the list. Each cell offers up to four ways on, so the time can grow like O(4^(m × n)).

The waiting list can hold O(m × n) routes, each with up to m × n cells. That is O((m × n)²) space.

## Explore in rings from the entrance

Most of that work walks through cells we have already been to. So let's visit each cell only once. It is tempting to follow one route as deep as it goes, and return the first exit it meets. The picture below tries that. Watch the exit in the top row.

<figure data-figure="first-exit"></figure>

The walk was one step from the nearest exit, and went the other way. It returned 4, but the answer is 3. Visiting each cell once is a good idea. The order was wrong.

We want the first exit we meet to be the nearest. So visit the cells in order of distance: first all cells one step away, then all cells two steps away, and so on. A queue does this, a line where cells join at the back and leave from the front. This order is called breadth-first search.

The entrance goes in first, with number 0. Take the front cell off. If it is an exit, return its number. Otherwise each open neighbour with no number yet gets one more, and joins the back.

The picture below runs it on the same maze. Watch both exits: the search sees them both, and the nearer one comes off first.

<figure data-figure="rings"></figure>

### Why the first exit is the nearest

Taking off a cell numbered `k` only adds cells numbered `k + 1`, and they join at the back. So the numbers in the queue never go down from front to back, and cells come off in order of distance.

That gives us two things. The first number a cell gets is its smallest, so one visit is enough. And when an exit comes off, every cell still to come has the same number or a bigger one.

If the queue runs empty, we have visited every cell we can reach and none was an exit. The answer is -1.

### Traps

The entrance is not an exit. In the picture it sits on the border, so a check without `steps > 0` would return 0. Test `border-entrance-trap` catches this: its answer is -1.

Distance is measured on foot. In test `long-way-round` the gap in the wall is three cells away in a straight count, but seven steps along the path.

Mark a cell when it joins the queue, not when it leaves. Otherwise several neighbours can each add it before its turn comes. The answer stays right, but the repeats grow quickly on an open maze.

### Cost

Each cell joins the queue at most once, and checks four neighbours when it leaves. So the time is O(m × n). The marks and the queue hold at most m × n cells, so the space is O(m × n).
