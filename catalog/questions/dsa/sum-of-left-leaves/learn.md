## Pattern

A depth-first walk down a tree that carries one extra fact. Each node's answer depends on where it hangs, so the parent hands that down.

## Key insight

A node can check for itself that it is a leaf, but only its parent knows which side it is on. So each parent sends that fact with the child, and a leaf counts only when the fact says left.

## Questions that lead there

1. Show `question`. Which nodes are leaves? Which of them are left children?
2. Why isn't the 3 a left leaf, although it is a left child?
3. How would you find the leaves in code? Is adding them all enough? Show `every-leaf`, then step through it to the 8.
4. Looking only at the node 8, could you tell which side it is on? Who can?
5. How can the parent get that fact to its child during the walk?
6. What should the fact be for the root, which has no parent?
7. Show `carry`, then step through it. Why is 2 added but 8 is not? Why is nothing added at 3?
8. How many nodes can be waiting at once in a very deep tree?

## Traps

- **Counting every leaf.** Ask whether the question wants every leaf, or only some. Let them run `right-leaf`.
- **Counting every left child.** Ask whether a left child with its own child is a leaf. Let them run `left-chain-small`.
- **Counting a lone root.** Ask whose left child the root is. Let them run `lone-root`.

## Prerequisites

- Binary trees: root, parent, child and leaf.
- Visiting every node with a stack or recursion.
