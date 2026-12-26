## Breadth-first search per water component

It looks as if the fisher needs a clever route. But walking back over a cell costs nothing, so no choice of turn ever loses a fish. The picture below shows it on a plus shape.

<figure data-figure="turn-back"></figure>

So one start catches everything it can reach. Call that group of joined water cells a pool. Every start in the same pool catches the same fish, so the question is only which pool holds the most.

The simplest version walks the pool again from every water cell. It is right, but wasteful. On a 10 by 10 grid of water it makes 100 walks of 100 cells, and every walk finds the same total.

One walk per pool is enough. Mark the whole pool as visited during that walk, and never start from a marked cell. The picture below scans the last example this way. Watch the table called `visited`: a whole pool turns true at once, and the scan skips the rest of its cells.

<figure data-figure="scan"></figure>

The pool with the most cells holds 10 fish, and the richest single cell holds 8. Neither is the answer. The pair at the top right holds 11, so it is the fish that must be added up and compared.

### Add up one pool

A pool can bend and branch, and one cell sees only its own four sides. So keep a queue of cells still to add: a list where the first cell in is the first out.

Take the front cell and add its fish. Mark any unvisited water on its four sides and put it at the back. When the queue is empty, the pool is done. This is breadth-first search, and each pool is a connected component of the water.

<figure data-figure="walk"></figure>

Mark a cell when it joins the queue, not when it leaves. In the pool of four, two cells both touch the 4. Marked late, it would join twice and its fish would be counted twice.

### Why it's correct

Each pool has one cell the scan reaches first. Nothing has marked it, so a walk starts there. The walk follows every allowed move and no other, so it adds exactly the fish that a fisher starting there can catch. The pool is then marked, so it is added up once.

The near-miss is to clear a cell's mark on the way out, to search for one best route. On the plus shape that gives 11, but the answer is 13.

### Cost

For `m` rows and `n` columns, time is O(m·n). The scan reads each cell once. Each water cell joins the queue once and checks four sides.

Space is O(m·n), for the `visited` table and the queue.

## Depth-first search with visited tracking

The scan stays the same, but the code that adds up a pool gets shorter. Let a function do the walk by calling itself.

A call on a cell returns the fish it can still collect from there. Off the grid, on land or on a marked cell, that is 0. Otherwise it marks the cell and starts with that cell's fish. Then it asks the four sides and adds what each returns.

The picture below follows every call on a pool of two cells. Watch the second cell finish all four of its sides before the first cell gets its answer.

<figure data-figure="calls"></figure>

This is depth-first search: it follows one side as far as it goes before it tries the next. The pool's total comes back from the first call, and the scan keeps the largest.

### Why it's correct

A cell adds its own fish only in the call that marks it. Every later call on it returns 0. So the first call's total has each cell of the pool exactly once.

Leave the mark in place when the call returns. Clearing it turns this back into a search for one route, which misses two arms of the plus shape.

### Cost

Time is O(m·n): each water cell makes four calls, and each call does constant work besides.

Space is O(m·n), for the `visited` table and the open calls. A pool that fills the grid can leave 100 cells' calls open at once, which is safe here. On a much larger grid that could overflow the call stack, and the queue would be the better choice.
