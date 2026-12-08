## Record each parent, then climb from both nodes

Walk the tree once, from the root, and record every node's parent. That takes O(n) time and space, and from then on each node can find the one above it.

Climb from the node holding `a` toward the root. Record every node you pass, together with how many steps it took to reach it from `a`. The root is the last node recorded.

Now climb from the node holding `b`. Stop at the first node that was recorded on the first climb. That node is the lowest point where the two paths meet, and it is the one every path between the nodes has to pass through. The answer is the steps from `b` plus the steps from `a` to that node.

Take the first example, the tree `[1, 2, 3, 4, 5, null, 6]` with `a` = 4 and `b` = 6. The parents are: 2 and 3 under 1, 4 and 5 under 2, and 6 under 3. Climbing from 4 records 4 (0 steps), 2 (1 step) and 1 (2 steps). Climbing from 6 goes 6, then 3, then 1. Node 6 and node 3 were not recorded, and node 1 was. So the meeting point is the root, reached in 2 steps from 6. The answer is 2 + 2 = 4 edges.

Each node is visited once in the walk down and at most once on each climb, so the time is O(n), and the records take O(n) space. A tree that is one long chain makes the climbs long, but a climb never revisits a node.
