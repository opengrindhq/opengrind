## Pattern

Compute a value for each node from its children's values, then tally the results.

## Key insight

A node's subtree sum is its own value plus its children's subtree sums. So once the children are done, each node costs one step. Count every sum as it is made, and the most frequent ones fall out of the tally.

## Questions that lead there

1. How many nodes does the subtree of the root contain? How many subtrees does the tree have in all?
2. If you walk each subtree to add it up, how often does each node get visited across all those walks?
3. A node's subtree is its value plus its two children's subtrees. What do you need from the children to get the node's sum?
4. In what order should you visit the nodes so the children are always done first?
5. How would you keep track of how often each sum appears, and how would you pick out every sum tied for the top?

## Traps

- **Returning one sum when several tie.** Ask: "What if three sums each appear once?" Let them run `all-tied-trap`.
- **Leaving out the root.** Ask: "Is the whole tree also a subtree?" Let them run `root-counts-trap`.

## Prerequisites

- Binary trees, and walking them without recursion.
- Counting with a dictionary.
