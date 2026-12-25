## Pattern

Take the nodes in an order where every arrow points forward, and pass a running count for each color along the arrows.

## Key insight

All the routes that reach a node go on in the same ways. So keep one number for each color: the most any route can bring. When every node pointing into it is done, those numbers are final.

## Questions that lead there

1. Show `question`. Pick any path. How many of its nodes share one color?
2. How would you find the best path with no cleverness at all? Show `every-walk`, then step through it.
3. How often did that walk come to node 3? What was different each time, and what was the same?
4. Two routes meet at a node. One brings two x nodes, the other brings one y. Which one should the node remember?
5. So what should every node store, and how is it worked out from the nodes before it?
6. When is it safe to hand a node's counts on? Which nodes are safe at the very start?
7. What does taking one node change for the nodes it points at? Show `take`, then step through it.
8. What happens to the nodes of a loop in this order? Show `stuck`, then step through it.
9. How does the code tell at the end that there was a loop?

## Traps

- **Taking the longest path.** Ask whether the longest path always has the most of one color. Let them run `longest-not-richest`.
- **Keeping only one route at a node.** Ask what happens to the y that the shorter route brought. Let them run `example-4`.
- **Calling any second visit a loop.** Ask what it means when two routes meet at one node. Let them run `diamond`.
- **Looking for a loop only from node 0.** Ask whether node 0 can reach every loop. Let them run `self-loop`.
- **Returning the best count without checking for a loop.** Ask how many nodes were taken. Let them run `loop-in-the-middle`.

## Prerequisites

- A graph stored as lists of outgoing arrows.
- Following arrows from a node, and what a loop is.
- Counting letters in an array of 26 numbers.
