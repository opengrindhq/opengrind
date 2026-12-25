## Pattern

One pass over a linked list, remembering only two earlier positions.

## Key insight

For each turning point, the nearest one behind it is the last one met, and the farthest is the first one in the list. Every other turning point behind it lies between those two, so it can't give the smallest or the largest distance.

## Questions that lead there

1. Show `question`. Which nodes are turning points, and why is neither of the two equal nodes one?
2. Which other nodes must you look at to judge one node? Which nodes can never count?
3. Show `spot`, then step through it. Where does the walk start and stop?
4. Suppose you wrote down every turning point's position. How many pairs could there be in a list of 100,000 nodes?
5. You have just reached a turning point. Which one behind it is the nearest? Which one is the farthest?
6. What about the ones between those two? Do you need to measure them?
7. So which positions must you remember? Show `measure`, then step through it.
8. What should you return when the walk finds only one turning point?

## Traps

- **Letting a tie count.** Ask: "Is a node strictly higher than a neighbour with the same value?" Show the picture tie-trap, step through it, then let them run `plateau-trap`.
- **Taking the widest gap between neighbouring turning points as the largest distance.** Ask: "Could two turning points with another between them be further apart?" Let them run `spread-trap`.
- **Forgetting the case of one turning point.** The smallest distance was never set. Ask what the code returns then. Let them run `one-peak`.

## Prerequisites

- Walking a linked list with a previous and a current node.
- Keeping the smallest value seen so far.
