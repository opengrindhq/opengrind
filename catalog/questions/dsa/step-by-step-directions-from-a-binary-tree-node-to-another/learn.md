## Pattern

Turn a tree into a map from each node to its parent, then solve a path question with the map.

## Key insight

Any walk between two nodes in a tree goes up to their lowest common ancestor and then down. Climbing is cheap once every node knows its parent.

## Questions that lead there

1. Must the walk pass through the root? Try two nodes that are siblings.
2. Which nodes can the walk pass on the way up from the start?
3. Climb from the destination. Where does that climb first meet a node from the start's climb?
4. The moves from the destination come out bottom first. In which order does the answer need them?
5. How many U moves does the start need before it reaches the meeting point?

## Traps

- **Climbing to the root.** Ask: "Do the two nodes need the root if they share a parent?" Let them run `siblings-under-one-parent`.
- **Writing the descent backwards.** Ask: "In which order do you find the moves while climbing?" Let them run `two-letter-descent`.

## Prerequisites

- Breadth-first traversal of a tree.
- Dictionaries or maps keyed by node.
- Sets, and what it means for two paths to share a prefix.
