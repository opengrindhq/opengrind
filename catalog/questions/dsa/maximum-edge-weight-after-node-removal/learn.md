## Pattern

One pass over a list of edges, leaving out the ones that fail a test and keeping the largest of the rest.

## Key insight

An edge names both of its ends, so the edge alone says whether it is deleted. No list of each node's links is needed.

## Questions that lead there

1. Show `question`. Which edges go when the marked node goes?
2. What happens to the weights of the other edges?
3. Suppose each node keeps a list of its links. Show `every-node`, then step through it. Which lists does the removed node appear in?
4. How many times was each edge written down?
5. Look at one edge by itself. What do you need to know to say whether it is deleted?
6. Is it enough to look at its first end? Show `one-end`, then step through it. Which edge went wrong?
7. Write the full test for one edge. Now show `read-once`, then step through it.
8. What should the best start at, so that the answer is right when no edge is left?
9. What are the time and the space now?

## Traps

- **Checking only the first end.** Ask: "Can the removed node be listed second?" Let them run `to-end-trap`.
- **Joining the two checks the wrong way.** Keeping an edge when one end *or* the other differs from the removed node keeps every edge, since its two ends differ. Let them run `example-1`.
- **Finding the largest weight first, then checking that edge.** Ask what they do when it is deleted. Let them run `example-1`.
- **Starting the best at -1, or taking the largest of an empty list.** Ask what is returned when every edge is gone. Let them run `example-3`.

## Prerequisites

- Looping over several lists by the same index.
- Keeping the largest value seen so far.
- What a node, an edge and a weight are.
