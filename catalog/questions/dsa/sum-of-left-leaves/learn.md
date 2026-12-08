## Pattern

Walk a tree and carry one extra fact down each step, so a node can be judged by where it sits.

## Key insight

Whether a node is a left child is known only from its parent. Pass that fact along with the node, and the leaf test becomes local: a leaf counts only when the fact says it came from the left.

## Questions that lead there

1. What makes a node a leaf? Is that enough to decide whether it is counted?
2. Can a node tell which side of its parent it hangs on? Who can tell it?
3. How could a walk pass that fact from each parent to its children?
4. Which nodes can you skip once you have decided about them?
5. Does the root count, and why or why not?
6. What happens to the stack if the tree is one long chain?

## Traps

- **Counting every leaf.** Ask: "Does the question ask for every leaf, or only some?" Let them run `right-leaf`.
- **Counting every left child.** Ask: "Does a left child with its own children count?" Let them run `left-chain-small`.

## Prerequisites

- Binary trees: children, leaves and the root.
- Stacks, or recursion, for visiting every node.
