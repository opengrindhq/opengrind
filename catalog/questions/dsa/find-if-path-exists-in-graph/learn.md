## Pattern

Reachability in an undirected graph: search outward from the source, and see whether the destination turns up.

## Key insight

An edge is useful only once one of its ends is reached. So look out from each vertex once, when it is taken from the stack, along its own edges. When no reached vertex is left to look out from, everything the source can reach is marked.

## Questions that lead there

1. Show `question`. Which vertices can you get to from the source in one step?
2. With only the edge list, how would you find every vertex the source can reach? Show `sweeps`, then step through it.
3. The edge 3–5 is first in the list. Why did it do nothing in the first two passes?
4. How bad can that get, for a long path listed from its far end back?
5. When we reach 1, which edges are worth looking at? How would you store the edges to find them at once?
6. Show `walk` at its start. What does the stack hold?
7. Step through `walk`. At vertex 2 there is nowhere new to go. What does the walk do next?
8. Why mark a vertex when it goes on the stack?
9. Show `no-route`, then step through it. The stack is empty. How do you know no route exists?
10. How many times can a vertex go on the stack? How many times is an edge looked at?

## Traps

- **Storing each edge at one end only.** Ask: "If an edge is written from 1 to 0, can you go from 0 to 1?" Let them run `reversed-edge`.
- **Looking only a step or two out.** Ask: "How long can a route be?" Let them run `three-hop-path`.
- **Stopping after one pass over the edge list.** Ask what happens when an edge is read before either end is reached. Let them run `three-hop-path`.
- **Not marking vertices.** Ask where the walk goes after it follows an edge to a vertex with no other neighbour. Let them run `example-2`.

## Prerequisites

- Neighbour lists, with each edge stored at both of its ends.
- A stack: the last item added is taken first.
- A list of true and false values, to mark what has been seen.
