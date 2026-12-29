## Pattern

Triangle search from edges: every triangle contains an edge, so take each edge and look for the node that closes it, best one first.

## Key insight

On one edge, two of the three degrees are fixed. The cheapest trio uses the third node with the lowest degree, so sort the neighbors by degree and stop at the first one that fits.

## Questions that lead there

1. Show `question`. Which nodes form a trio here, and which edges leave each one?
2. Show `edge-ends` up to the listed edges. If you add the three degrees, which edges have you counted twice?
3. Step to the end of it. How many do you take away, and why is it the same number for every trio?
4. How would you find every trio with no cleverness at all? Show `every-trio`, then step through it.
5. How many of the sets it tested were trios? How many sets is that for 400 nodes?
6. What does every trio contain that you already have a list of?
7. Take one edge. Where must the third node come from, and what one check is left?
8. Two nodes could both complete this edge. Which part of the sum changes, and which node do you want?
9. In what order would you try the neighbors, so that you can stop at the first that fits? Show `cheapest-third`, then step through it.
10. Point at edge 1–3 in that picture. Why is it safe to leave the grey neighbors alone?
11. What should the code return when no edge finds a third node?

## Traps

- **Forgetting the edges inside.** The plain sum of the three degrees is 6 too high. Let them run `lone-triangle`: it gives 6, and nothing leaves that trio.
- **Stopping at the first trio.** Ask: "Could a later edge do better?" Let them run `first-trio-not-best`: the first trio gives 3, and the answer is 0.
- **Taking the first neighbor that fits, with the lists unsorted.** Small tests all pass, because another edge of the best trio saves it. Let them run `dense-random`: it gives 531, and the answer is 521.
- **Skipping the check on the other end.** The cheapest neighbor of one end may not be joined to the other. Let them run `example-4`: it gives 1, and the answer is 2.
- **Starting the best at 0.** Ask what a graph with no trio returns. Let them run `example-3`: it gives 0, and the answer is -1.

## Prerequisites

- Storing a graph as neighbor lists, and as a grid of joined pairs.
- Sorting a list by a value looked up for each item.
