## Walk every route

A route can turn in eight directions at every square, and the first one that reaches the corner may not be the shortest.

The simplest way is to try them all. From the top-left corner, step to an open neighbour, then to one of its neighbours, and so on. Mark each square of the current route as used, so a route never crosses itself. On the way back, free the square, because another route may need it. Keep the smallest count that reaches the corner.

The picture below does this on the fourth example. Each way down the tree is one route, and each green circle is the corner reached again.

<figure data-figure="every-route"></figure>

It is correct, because no route is skipped. But this grid has four squares, and the tree enters a square 10 times. Each square can offer up to eight ways on, so the time grows like O(8^(n²)). The marks and the current route take O(n²) space.

## Expand outward one step at a time

Most of that work enters squares we have already been to. It is tempting to enter each square once and stop at the first route found. The picture below tries that on the first example. Watch the number the middle square gets.

<figure data-figure="first-route"></figure>

The walk reached the middle square late, as square 3, and then never looked at it again. So it returned 5, but the answer is 3. Test `two-routes` catches the same mistake. Entering each square once is a good idea, but only if the first visit comes by a shortest route.

So visit the squares in order of distance. Keep a queue, a line where squares join at the back and leave from the front. It starts with the top-left corner, numbered 1. Take the front square off. Each open neighbour with no number yet gets one more, and joins the back. This order is called breadth-first search.

The picture below runs it on the same grid. Watch the middle square again: this time it gets 2. Watch the numbers in the queue too. They never go down from front to back.

<figure data-figure="layers"></figure>

### Why the first number is the right one

The queue starts with one square, numbered 1. Taking off a square numbered `k` adds squares numbered `k + 1` at the back. So squares leave the queue in order of their numbers.

The first square to reach a neighbour therefore has the smallest number of all the squares that touch it. A later one could match that number, but never beat it. When the corner comes off, its number is the answer.

If the queue runs empty first, every square the start can reach has been tried. The corner is not one of them, so the answer is -1. A blocked corner gives -1 before the search begins.

### Traps

Diagonal moves count. On test `diagonal-step`, the four straight moves can't even leave the start, but the answer is 3.

Count squares, not moves. The start is numbered 1, so a grid of one open square gives 1.

Mark a square when it joins the queue, not when it leaves. Otherwise several neighbours could each add the same square.

### Cost

Each square joins the queue at most once and checks its eight neighbours when it leaves. There are n² squares, so the time is O(n²). The marks and the queue hold at most n² squares, so the space is O(n²).
