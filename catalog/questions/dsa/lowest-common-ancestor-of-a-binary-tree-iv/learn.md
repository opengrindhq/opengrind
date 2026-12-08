## Pattern

One pass that counts how many of the listed nodes sit under each node, then picks the deepest node whose count is full.

## Key insight

A node covers every listed node exactly when its count is the full number. The covering nodes lie on one chain from the root, so the deepest of them is the answer. Counting children before their parent gives every count in a single pass.

## Questions that lead there

1. With one listed node, what is the answer? With two, could the answer be above the first node you tried?
2. Can a listed node be the answer? What does that say about how you count it?
3. For a node, what do you need to know about its children to know how many listed nodes sit under it?
4. Which order visits the children before the parent?
5. Which node is the first one with a full count in that order, and why is it the deepest?

## Traps

- **Only two listed nodes.** Ask what happens with a third node. Let them run `three-spread`.
- **Forgetting the node itself.** Ask whether a node is beneath itself. Let them run `self-trap`.
- **Climbing from the parent.** Same bug, found through the parent chain. Let them run `self-trap` too.

## Prerequisites

- Walking a binary tree and reading its children.
- Breadth-first order, and why children come after their parent in it.
