## Compare every route

The shortest route is not always the best one. It may run over charging cells that a longer route avoids. So we need to know what "best" means before we search.

Write a route's cost as three numbers, `(charges, battery, moves)`. Compare two of these triples from left to right. The first number that differs decides, and the numbers after it don't matter. So `(0, 4, 4)` beats `(1, 1, 2)`.

The simplest plan is to list every route and keep the smallest triple. Routes that enter a cell twice can be left out, because cutting out the loop only lowers the cost.

The picture below does this on the second example, which has four routes. Watch the tinted column: it is the one that decides.

<figure data-figure="every-route"></figure>

It is correct, but the number of routes explodes. From corner to corner, a grid of 5 by 5 has 8,512 of them. A grid of 6 by 6 has over a million. The time is up to O(3^(R*C) * R*C), since each cell offers at most three new ways on. Storing the routes takes the same space.

## Cheapest route by a triple cost

Many routes pass through the same cell. We only need the smallest triple to reach that cell, because what follows costs the same whichever way we came.

Which cell's triple can we trust first? The smallest one still waiting. A move adds `(1, 0, 1)` or `(0, 1, 1)`, so a triple only grows along a route. Any other way to that cell must pass through a waiting cell, which already costs at least as much.

So take the smallest waiting triple, call it final, and try its neighbours. Repeat until the destination is taken. This is Dijkstra's algorithm, with a triple in place of a single distance. A priority queue, a structure that hands back its smallest item, holds the waiting cells.

The picture below runs it on the fourth example. Watch row 0, column 2. It is reached in only two moves, but it costs two charges. The search takes the destination, five moves away, before that cell gets its turn.

<figure data-figure="cheapest-first"></figure>

### Why triples are safe

Dijkstra's algorithm needs two things from a cost. Adding a move must never make it smaller, and adding the same move to two costs must keep their order. Triples compared from left to right have both.

The order of the numbers is the whole question. Put moves first and the search returns the shortest route. Test `detour-trap` catches that: it returns `[2, 1, 3]`, and the answer is `[0, 5, 5]`.

Two facts about this grid are worth knowing:

- **Moves never break a tie.** Each move uses one charge or one battery, so moves is always charges plus battery. If those two tie, moves ties too.
- **A cell's first triple is its last.** Every way into a cell adds the same amount, and the smallest neighbour comes first. The check that skips outdated entries is the usual safeguard, and it never fires here.

### Cost

Each cell joins the queue once and tries at most four neighbours. A queue of up to R*C cells takes O(log(R*C)) time to add or remove one. So the time is O(R*C log(R*C)), and the triples and the queue take O(R*C) space.
