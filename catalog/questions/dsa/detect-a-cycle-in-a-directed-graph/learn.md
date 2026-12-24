## Pattern

Topological sort, by Kahn's algorithm: keep finishing nodes that no arrow leads into. If some are always left over, there is a cycle among them.

## Key insight

A node with no arrow leading into it can't be on a cycle, so it and its arrows can go. A node on a cycle always has an arrow in from another node on the cycle, or from itself, so its count never reaches zero.

## Questions that lead there

1. Show `question`. Can you find a walk that comes back to where it started? Which nodes are on it?
2. How would you check one node with no cleverness at all? What does it cost to do that for 10,000 nodes and 10,000 arrows?
3. What if you walked once, and stopped at any node you had seen before? Show `seen-before`, then step through it. At the last step, ask whether anything leads back.
4. Look at a node with no arrow leading into it. Could it be on a cycle?
5. If that node can't be on a cycle, what about the arrows that leave it?
6. What is the least you must remember about each node to know when it becomes free?
7. Show `finish`, then step through it. Before each step, ask which count will drop and whether that node becomes free.
8. At the last step nothing is free. Pick any red node and walk back along the arrows between red nodes. What must happen in the end?
9. Show `all-finished`, then step through it. Why does node 3 cause no trouble this time?
10. So what do you compare at the end to get the answer?

## Traps

- **Calling a second arrival a cycle.** Ask: "Two arrows reach node 3. Did you go round in a circle?" Let them run `diamond-with-loner`.
- **Starting from node 0 only.** Ask what happens to nodes that node 0 can't reach. Let them run `zero-start-trap`.
- **Leaving out an arrow from a node to itself.** Ask what the count of node 0 should be, and what could lower it. Let them run `self-loop`.
- **Never adding the nodes that become free later.** Ask what happens to node 1 once node 3 is finished. Let them run `arrows-into-root`.

## Prerequisites

- Graphs with arrows, stored as a list of neighbours for each node.
- A queue, where the first in is the first out.
