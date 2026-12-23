## Pattern

Tree diameter and centre: reduce each tree to one number, then combine the two.

## Key insight

A path over the new edge is longest when it runs to a farthest node on each side. So join each tree at a centre, a node whose farthest distance is smallest. That distance is half the tree's diameter, rounded up.

## Questions that lead there

1. Show `question`. What is the longest path in each tree on its own?
2. Show `two-joins` up to the end to end join. What does the longest path run through now?
3. Now show the middle to middle join. Why is it shorter?
4. How would you find the best join with no cleverness, and what would it cost?
5. After a join, which paths are new, and which were there already?
6. For a path over the new edge, what do you need to know about the node it enters a tree by?
7. Show `reaches`, then step through it. Which nodes reach least, and does the choice in one tree change the other?
8. The table used one walk from every node. If the longest path has `d` edges, how small can a reach be?
9. How do you find the longest path without trying every start? Show `two-walks`, then step through it.
10. Which three numbers do you compare at the end, and when does each one win?

## Traps

- **Rounding half the diameter down.** Ask: "A tree with one edge: how far is each end from the other?" Let them run `one-edge-each`.
- **Adding one to the larger diameter.** Ask: "Join a single node to the middle of a long path. Does the longest path grow?" Let them run `path-plus-single`.
- **Forgetting the paths inside each tree.** Ask what happens when one tree is much longer than the other. Let them run `long-path-tiny`.
- **Stopping after one walk.** Ask: "What if the walk starts in the middle of the longest path?" Let them run `example-2`.
- **Walking with recursion.** Ask how deep the calls go on a path of 100,000 nodes. Let them run `large-path-star`.

## Prerequisites

- Trees as lists of neighbours.
- Breadth-first search, which reaches the nearest nodes first.
