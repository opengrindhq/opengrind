## Pattern

Cycle detection in an undirected graph: one depth-first walk over each part, remembering where each node was reached from.

## Key insight

The edges that first reached each node already join all the seen nodes in a part. So an edge to a seen node is a second way there, and closes a loop. The one exception is the edge to the parent, which is the edge we came in on.

## Questions that lead there

1. Show `question`. Is there a loop here? How did you spot it?
2. Pick one edge. How could you check whether a loop uses it? Show `take-out`, then step through it.
3. Why does a route that avoids the edge prove there is a loop?
4. How much work is that for a graph of 10,000 nodes with no loop?
5. Say we walk the graph once, marking nodes as we reach them. What could it mean to meet a node that is already marked?
6. Show `walk`, and step to edge 2–0. Node 0 is marked. Is that a loop? What do we need to remember to tell?
7. The first part is done. Which nodes has the walk not seen, and what should the code do about them? Step on to node 3.
8. Step to the end. Why is edge 5–4 different from edge 6–3?
9. Show `no-loop`, then step through it. Why is it safe to say `false` when the stack runs out?
10. How many times is each node taken, and each edge looked at?

## Traps

- **Calling the edge back to the parent a loop.** Ask: "Two nodes, one edge. What does each one see?" Let them run `two-joined`.
- **Walking only from node 0.** Ask which nodes that walk can never reach. Let them run `cycle-on-second-island`.
- **Counting edges.** Ask: "Do loose nodes change whether there is a loop?" Let them run `triangle-with-loose-nodes`.
- **Checking only for triangles.** Ask: "Is a square a loop?" Let them run `square-with-spare-node`.

## Prerequisites

- Neighbour lists, with each edge listed at both of its ends.
- A stack: the last item added is taken first.
- A list of true and false values, to mark what has been seen.
