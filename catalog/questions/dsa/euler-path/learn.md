## Pattern

A walk on a graph that uses every edge exactly once (an Eulerian path). First count the edges at each node to find the two ends. Then write the walk from its last node, with a stack.

## Key insight

A node with an odd number of edges must be an end of the walk. Start at one, and the first place you get stuck is the other end. Write it last and step back. Any edge still unused on the way starts a loop that comes back to the same node, so it fits in right there.

## Questions that lead there

1. Show `question`. What may be repeated, and what may not?
2. How would you find a walk with no cleverness at all? What makes that slow?
3. Think of a node in the middle of a walk. How many of its edges does one visit use?
4. So what does an odd number of edges say about a node? Show `count-edges`, then step through it.
5. What if four nodes are odd? Show `four-odd`, then step through it.
6. Where can you start when no node is odd?
7. Go back to the graph of five nodes and show `from-the-end`. Start at node 0 and take unused edges. The walk gets stuck at node 2 with edges left over. What does that tell you about node 2? Step through it until 2 is written.
8. Node 1 still has an unused edge. Does it belong before or after the part already written?
9. Where does that loop have to end, and why? Step on to the last step.
10. Two separate triangles have no odd node. Is there a walk? Show `two-pieces`, then step through it.
11. How can the code tell that some edges were never reached?

## Traps

- **Trusting the count alone.** Even counts say nothing about whether the edges hang together. Ask what the walk's length should be. Let them run `two-triangles`.
- **Always starting at node 0.** Ask which nodes have an odd number of edges. Let them run `example-1`.
- **Stopping the first time the walk is stuck.** Ask: "Which edges are still unused, and which node do they touch?" Let them run `example-4`.
- **Writing nodes down as they are reached.** The loop then lands after the end of the walk. Ask where the loop began. Let them run `example-4`.
- **Marking an edge as used from one end only.** Each edge is in two lists. Ask what the other end still believes. Let them run `example-3`.

## Prerequisites

- Graphs as lists of neighbours.
- A stack, and the idea of a depth-first walk.
