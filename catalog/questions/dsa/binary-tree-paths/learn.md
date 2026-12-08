## Pattern

A walk from the root down to every leaf, collecting one route at each leaf.

## Key insight

A route to a leaf is the route to its parent plus one node. If you add a value when you go down and remove it when you come back up, one list always holds the route you are on, and each leaf sees only its own route.

## Questions that lead there

1. What is a path, in your own words? Where does it end?
2. How do you know a node is a leaf?
3. After you finish the left subtree, what should the list hold when you come back up?
4. Suppose you add the values going down and never remove any. What is in the list when you reach a leaf on the right?
5. What must happen to the list each time you finish a node?

## Traps

- **Treating a node with one child as a leaf.** Ask: "Does the node that has only a left child have a leaf below it?" Let them run `single-child-middle`.
- **Never removing a value.** Ask: "What does the list hold after the left leaf?" Let them run `fork-at-root`.

## Prerequisites

- Recursion on a tree: visit the children, then return.
- Strings, and joining a list of pieces with a separator.
