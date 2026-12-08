## Pattern

A tree problem where each node's answer comes from its whole level, with the node's own group removed. Process one level at a time.

## Key insight

A node's cousins are everything on its level except its siblings. The level's total minus the siblings' total (self included) gives the answer. The siblings are the children of one parent, so their total is worth computing once per parent.

## Questions that lead there

1. What makes two nodes cousins? Is a node its own cousin?
2. What is the answer for a node whose level holds only itself? Why?
3. Which nodes on the same level must be left out for one node? How do you find them?
4. If you knew each level's total, how would you get a node's answer from it?
5. Which level's total does a child need: its parent's level or its own?
6. What would go wrong if you replaced one sibling before the others had read their group?

## Traps

- **Counting siblings as cousins.** Ask: "Do two children of the same parent sit in different places?" Let them run `sibling-trap`.
- **Reading replaced values.** Ask: "When the first child has been replaced, what does the second child's group total now hold?" Let them run `in-place-trap`.
- **Forgetting the root is 0.** Ask: "What does the root have on its level?" Let them run `single-node`.
- **Deep trees.** Let them run `deep-chain`, where a recursive walk can run out of stack.

## Prerequisites

- Walking a binary tree, level by level or by depth.
- Keeping a total while changing the values that produced it.
- Why a value must be read before it is replaced.
