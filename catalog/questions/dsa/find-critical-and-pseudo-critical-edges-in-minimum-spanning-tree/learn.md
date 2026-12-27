## Pattern

Minimum spanning tree, rebuilt once or twice for each edge: leave the edge out, then start from it.

## Key insight

We never need all the cheapest trees, only their total. Leave an edge out and see whether that total can still be reached. Then start from the edge and see again.

## Questions that lead there

1. Show `question`. Which edge can't you do without, and why?
2. This graph has three cheapest trees. Show `three-trees`. What do they share, and where do they differ?
3. So what makes an edge critical, and what makes it pseudo-critical? Now show the kinds of edge.
4. Could you list every spanning tree when there are 200 edges? What single number would be enough to compare with?
5. How do you build one cheapest tree? Show `one-tree`, then step through it. Why is the third light edge skipped?
6. Take an edge away and build again. What does it mean if the total goes up? What if a vertex can't be reached?
7. Say the total stays the same without the edge. Does that prove some cheapest tree uses it? What would you build to find out?
8. Show `two-rebuilds`, then step through it. Before each step, guess what kind of edge it is.
9. The first tree skipped edge 2. Why is it still in the answer?
10. Can an edge fail both tests? Show `heavy-edge`, then step through it.
11. How many trees do you build for m edges, and what does each one cost?

## Traps

- **Testing only the first tree's edges.** Ask: "Three edges weigh the same and the tree needs two. Which edge did you never ask about?" Let them run `triangle-of-ones`.
- **Calling every edge of the first tree critical.** Ask: "Could another edge of the same weight take its place?" Let them run `mixed-ties`.
- **Forgetting to count the edges of a rebuilt tree.** Ask: "Take away the only edge there is. What does the rebuilt tree weigh, and is it a tree?" Let them run `single-edge`.
- **Calling every edge that isn't critical pseudo-critical.** Ask: "Does any cheapest tree use the heavy edge?" Let them run `heavy-closing-edge`.
- **Returning places in the sorted order.** Ask: "After sorting, how do you know which edge this was in the input?" Let them run `heavy-ends`.

## Prerequisites

- Building one minimum spanning tree by reading the edges from the lightest up.
- Union-find, to tell whether two vertices are already in one group.
- Sorting a list of indices by a key.
