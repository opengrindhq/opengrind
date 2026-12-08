## Pattern

Visit every node of a tree and change something at each one, where the change at a node depends on its subtrees.

## Key insight

Each subtree is inverted independently of the rest. Once both children are done, the parent only needs to swap them.

## Questions that lead there

1. Which nodes have their children change, and which nodes keep theirs?
2. If the subtrees below a node are already inverted, what is left for the node to do?
3. What should happen to a node that has only one child?
4. What does the function return for an empty tree, and what happens if you touch a missing root?
5. Could you do the same job without changing the original tree?

## Traps

- **Swapping only the top.** Ask what happens to the nodes two levels down. Let them run `uneven-shape`.
- **Skipping a lone child.** Ask where a single child should end up. Let them run `left-only`.
- **Crashing on the empty tree.** Ask what the code does before it checks for a root. Let them run `empty-tree`.

## Prerequisites

- Binary trees: nodes, left and right children.
- Recursion on a tree: handle the children, then the node.
- Swapping two values through temporary names.
