## Walk from every node

From each node, follow the edges one by one, recording the step number of every node you pass. If you reach a node you already recorded in this same walk, you have found a cycle. Its length is the current step minus that node's recorded step. A walk that reaches -1 has no cycle.

Doing this from every start is correct. But a walk can be as long as the whole graph, and there are n starts, so the time is O(n²) in the worst case, with O(n) space for each walk's record.

## Label each walk

Every node has one outgoing edge, so each walk is forced. Two walks that meet at a node share everything after it. So a node only needs to be walked once in total. Give each walk its own label, and remember, for every node, which walk reached it and at which step.

Start a walk only from a node no earlier walk reached. Follow edges while the node is unvisited. Then one of three things happens:

- The walk reaches -1. There is no cycle from this start.
- The walk reaches a node from an earlier walk. Its cycle, if any, was found then, and this walk adds nothing new.
- The walk reaches a node with its own label. That node sits on a cycle of length `step - step_of[node]`.

Each node is written and read a constant number of times, so the whole graph costs O(n) time and space.

Walk through `[1, 2, 0, 1]`. From node 0 the steps are 0 → 1 → 2 → 0. Node 0 was recorded at step 0 by this walk, and the walk is now at step 3, so the cycle has length 3. Starts 1 and 2 are already labelled, and start 3 walks into node 1, which belongs to an earlier walk, so it adds nothing. The answer is 3.
