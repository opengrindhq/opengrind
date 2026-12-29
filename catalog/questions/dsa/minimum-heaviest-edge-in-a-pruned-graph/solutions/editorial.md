## Cheapest worst edge from node 0 backwards

It looks as if we must choose which edges to delete at every node, and there are far too many choices to try.

### A rule that goes wrong

The threshold limits how many edges a node keeps, and we want light edges. So let each node keep its lightest ones, up to the threshold. The picture below runs this rule on the test `cheap-loop-trap`, with a threshold of 1. Watch where the light edges lead.

<figure data-figure="cheap-loop"></figure>

The rule looks at weights and never asks where an edge goes. A node may need a heavy edge, because it is the only way out.

### One edge per node is enough

So think about routes instead. A node needs only one route to node 0. That route is as heavy as its heaviest edge; the total doesn't matter. The picture below compares the routes from node 3 in the first example.

<figure data-figure="routes"></figure>

Once node 3 reaches node 1, it can follow node 1's own best route. So each node keeps just one edge, the first edge of its best route. The threshold is at least 1, so it never stops us. We can forget it.

What is left is one number for each node: the lightest possible heaviest edge on a route to node 0. Every node must get out, so the answer is the largest of these numbers.

### Work back from node 0

One way is to guess a limit, drop every heavier edge, and check that all nodes still reach node 0. A binary search over the weights finds the smallest limit that works, at the cost of one full search per guess. We can get every node's number in a single search.

Start at node 0 and follow the edges backwards, from the node an edge enters to the node it leaves. Say a node's number is `cost`, and an edge of weight `w` leads into it. The node at the other end can then have the larger of `cost` and `w`. Keep it if it beats that node's old number.

Always take the smallest number still waiting. A min-heap, which hands back its smallest entry quickly, holds them. The picture below runs the first example. Watch nodes 1 and 3: their first routes are short but heavy, and lighter ones come later.

<figure data-figure="walk"></figure>

This is Dijkstra's algorithm, with the larger of two numbers where it usually adds them.

### Why it is correct, and what breaks it

Take the smallest waiting entry. Any other route from that node must pass through some waiting node on its way to node 0. That node's number is the same or larger, and extra edges never make a route's heaviest edge lighter. So the number taken is final.

The purple edges show why the threshold is safe. Each node's edge leads to a node that was taken earlier, so following them can't go round in a loop. They must end at node 0.

Two slips are common. Adding the weights gives 9 on `walk-down-chain`, where the answer is 4. Keeping the first number written for each node gives 20 on `detour-is-lighter`, where the answer is also 4.

If a node's number is still infinite at the end, it has no route to node 0, so return -1.

### Cost

With n nodes and m edges, building the backward lists takes O(n + m). Each node's edges are tried once, because out-of-date entries are skipped. So at most m entries enter the heap after the first, and each costs O(log m). That is O(n + m log m) time. The lists, the numbers and the heap take O(n + m) space.
