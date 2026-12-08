## Pattern

Walk a tree once from the root and pass information down to each child, then compare what you collected for two nodes.

## Key insight

Two nodes are cousins only when both facts hold: they are at the same depth, and they have different parents. Each fact is simple on its own. A single walk that carries depth and parent down the tree gets both.

## Questions that lead there

1. What two facts about a node do you need to decide whether it is a cousin of another?
2. Two nodes are at depth 2. What must be true of their parents for them to be cousins?
3. How does a child know its depth when you only visit its parent?
4. What should the root report as its parent, and why?
5. Does the walk have to stop once it finds the first of the two values?

## Traps

- **Treating siblings as cousins.** Ask what the question says about nodes that share a parent. Let them run `deep-siblings`.
- **Ignoring depth.** Ask whether two nodes at different depths can still be cousins. Let them run `uneven-depths`.
- **Asking for a shared grandparent.** Ask whether the question says anything about the parents' own parents. Let them run `far-cousins`.

## Prerequisites

- Recursion over a binary tree, with left and right children.
- Passing values down a recursive call and returning results at the top.
