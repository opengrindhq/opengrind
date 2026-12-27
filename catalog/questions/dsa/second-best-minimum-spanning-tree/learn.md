## Pattern

Minimum spanning tree, then one swap: each left-out edge comes in, and one edge on the tree's path between its ends goes out.

## Key insight

The answer is one swap away from the cheapest tree. For each left-out edge, drop the heaviest edge on its path that is strictly lighter than it. On a tie, that is the next lighter weight, because an equal swap changes nothing.

## Questions that lead there

1. Show `question`. What is the cheapest way to link every vertex, and what does it cost?
2. How would you build that tree for any graph? Show `build`, then step through it. Why keep the edges it leaves out?
3. Could you list every spanning tree and take the second total?
4. Put one left-out edge into the tree. What shape appears? Show `one-swap` up to the edge that comes in.
5. Which edges could go out now, and which one gives the smallest rise? Show the last stage.
6. Could the answer need two swaps? Show `one-is-enough`, then step through it.
7. How do you read the path between two vertices of a tree? Show `climb`, then step through it. Which end moves, and why?
8. What if the edge coming in weighs the same as the heaviest edge on its path?
9. So why keep two weights and not one? Show `prices`, then step through it. Before the second step, guess which edge goes out.
10. When is there no answer at all? Show `free-swap`, then step through it.
11. What does it cost to read one path, and how many paths are there?

## Traps

- **Counting a free swap.** Ask: "You swapped an edge for one of the same weight. Did the total change?" Let them run `triangle-ties`.
- **Giving up on a tie.** Ask: "The heaviest edge on the path weighs the same. Is it the only edge you could drop?" Let them run `tie-needs-second-edge`.
- **Losing the old heaviest weight.** Ask: "A heavier edge turns up later on the path. Where does the old one go?" Let them run `tie-weights-1-2-2-relabelled`.
- **Reading weight zero as nothing found.** Ask: "Can an edge of weight zero go out?" Let them run `zeros-and-max`.
- **Forgetting the case with no answer.** Ask: "What if the graph is already a tree?" Let them run `example-2`.

## Prerequisites

- Building one minimum spanning tree by reading the edges from the lightest up.
- Union-find, to tell whether two vertices are already in one group.
- Walking a tree from its root to store each vertex's parent and depth.
