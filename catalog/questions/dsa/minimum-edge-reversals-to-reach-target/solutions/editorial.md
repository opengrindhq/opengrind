## Count reversals, not edges

Walking an edge in its own direction costs nothing. Walking it against its direction costs one reversal, because that edge has to be flipped first. So every step costs 0 or 1, and the job is to find the cheapest walk from `start` to `target`.

Counting the length of a route is wrong. A short route can need several reversals, while a longer one points the right way and needs none.

## Free steps go first

Use a queue with two ends, and start it with the start node at cost 0. Take a node from the front. For a free step to a node whose cost drops, push that node to the front, because it costs no more than the node we are on. For a reversing step, the cost goes up by one, so push that node to the back. A node's cost only ever goes down, so update it only when a cheaper value turns up. When the queue is empty, the target's cost is the answer, or -1 if it was never reached.

Walkthrough on example-1: `n = 4`, edges `0 -> 1`, `2 -> 1`, `2 -> 3`, `start = 0`, `target = 3`.

| Taken from queue | Step | Cost now | Queue after |
|---|---|---|---|
| 0 (start) | free step along 0 -> 1 | node 1 costs 0 | [1] |
| 1 | reverse 2 -> 1 to reach 2 | node 2 costs 1 | [2] |
| 2 | free step along 2 -> 3 | node 3 costs 1 | [3] |
| 3 | target taken | answer 1 | [] |

Each node's cost is final the first time it leaves the queue. The approach takes O(n + m) time and O(n + m) space, because each edge is looked at from both of its ends.
