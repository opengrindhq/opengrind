## Search from each node for a loop

A node can look harmless and still lead into trouble several arrows later. So one look at its own arrows is not enough.

There are only so many nodes. A route that never ends must therefore come back to a node it already passed, and that is a loop. So a node is safe exactly when no route from it reaches a loop.

The simplest way is to search from every node. Follow each route, and remember which nodes are on it. If an arrow leads back to one of them, we found a loop, and the starting node is not safe. This is a depth-first search: follow one route as far as it goes, then back up and try the next arrow.

The picture below does this on the fourth example, one whole search at each step. Watch how the same nodes keep coming back in the middle column.

<figure data-figure="search"></figure>

It is correct, because each search tries every route until one goes round. But the seven searches make 19 visits to seven nodes. On a line of 10,000 nodes, the searches make about 50 million visits. With `n` nodes and `m` arrows, that is O(n × (n + m)) time and O(n) space.

## Settle nodes backwards from the dead ends

Each search works out again what earlier ones already knew. We want to decide each node once.

Some nodes are easy: a node with no arrows out is safe at once. Any other node is safe exactly when all its arrows lead to safe nodes. So work back from the dead ends, and let each safe node tell the nodes that point at it.

For each node, count the arrows it still waits on. At first that is all of its arrows. When a node is settled as safe, each node with an arrow into it waits on one fewer. A count of zero means every arrow leads somewhere safe, so that node is safe too.

The safe nodes that have not passed on the news wait in a queue, a line where the first in is the first out. In the picture below, watch node 4. It has two arrows, so it joins the queue only when both are crossed off.

<figure data-figure="settle"></figure>

This is a topological sort of the reversed graph, the same graph with every arrow turned round. Working from the counts like this is Kahn's algorithm.

### Why it works

A node is settled only when all its arrows lead to safe nodes. Whichever arrow a route takes first, it goes on from a safe node, so it must end.

A node that is never settled keeps an arrow to a node that is never settled, maybe itself. Follow those arrows and you never reach a dead end. So a route can go on for ever, and the node is not safe. Nodes 0, 1 and 2 are stuck this way, and so is node 3, which only leads into the loop.

### The traps

- **Looking one arrow ahead.** Node 4 has an arrow to 5, which is not a dead end, yet 4 is safe. On `[[1], [2], [3], []]`, checking only the next node misses 0 and 1.
- **Taking a second visit for a loop.** In `[[1, 2], [3], [3], []]`, two routes meet at 3 and both end there. Only a route that meets itself is a loop.
- **Returning the settling order.** The picture settles 6, then 5, then 4. The answer must be in ascending order, so read the marks from node 0 up.

### Cost

Each node joins the queue at most once, and each arrow is crossed off at most once. That is O(n + m) time. The counts and the lists of who points at whom take O(n + m) space.
