## Pattern

Answers that depend on the children of a node: compute them bottom-up, so each node's value is ready when its parent needs it.

## Key insight

A zigzag that starts going left from a node is one step plus a zigzag that starts going right from its left child. Keep two numbers per node, one for each first step, and every node is then built from its children.

## Questions that lead there

1. Pick one node. Once you take a left step, which side must the next step take?
2. Where can the longest zigzag begin? Must it begin at the root?
3. If you knew the longest zigzag starting with a right step from a child, what would you add to get one for its parent going left?
4. What value should a missing child give, and why?
5. In what order can you visit the nodes so that every child is done before its parent?

## Traps

- **Starting at the root only.** Ask where the longest zigzag in your picture begins. Let them run `off-root-zigzag`.
- **Counting only left starts.** Ask what happens when the first step goes right. Let them run `right-first`.
- **Calling a straight run a zigzag.** Ask whether two left steps in a row alternate. Let them run `straight-left-chain`.

## Prerequisites

- Binary tree traversal, including visiting children before their parent.
- Keeping one value per node in a map or an array indexed by node.
