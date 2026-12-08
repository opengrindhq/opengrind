## Pattern

Try every node as a starting point, and at each one compare two trees together, pair by pair, stopping at the first difference.

## Key insight

A copy has to start at some node of the big tree, so try every node as a start. At each start, the shapes must agree at every pair of positions: value, left child, and right child, with a missing child matching only a missing child.

## Questions that lead there

1. Which nodes of the big tree could be the top of a copy?
2. Two nodes can have the same value. What else must match before you call it a copy?
3. When one node has a left child and the other has none, what should the check say?
4. How do you compare the two trees, one level at a time or one branch at a time, and when do you stop?
5. What is the cost if you try every start and each comparison goes all the way down?

## Traps

- **Matching values only.** Ask whether the children below the matching top node also have to match. Let them run `values-only-trap`.
- **Missing children.** Ask what the check says when one side has a child and the other side does not. Let them run `missing-child-trap`.

## Prerequisites

- Binary trees: nodes, children, and what a subtree is.
- Walking two structures together, pair by pair.
