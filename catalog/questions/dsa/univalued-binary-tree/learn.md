## Pattern

Depth-first search over a tree: visit every node once, compare it with one fixed value, and stop at the first mismatch.

## Key insight

If all the nodes hold one number, that number is the root's. So compare each node with that single target: if they all equal it, they all equal each other.

## Questions that lead there

1. Show `question`. Is the answer true or false for this tree, and which node told you?
2. You could compare every pair of nodes. How many pairs do 100 nodes make?
3. If all the nodes did hold one number, which node could tell you that number straight away?
4. Every node equals that target. What does that say about any two nodes?
5. Now you need to reach every node. When you go down one side, how do you remember to come back for the other?
6. Show `all-match`, then step through it. Before each step, ask which node is taken next.
7. When are you sure the answer is true?
8. Show `one-differs`, then step through it. Why is it safe to return with three nodes unchecked?
9. Would it be enough to check the root's two children? Show `too-shallow`, then step through it.
10. How would you write the same walk as a function that calls itself? What does it return for a missing node?

## Traps

- **Only the root's children.** Ask what a matching child says about the nodes below it. Let them run `right-differs-deep`.
- **Only the left side.** Ask which nodes the walk never reaches. Let them run `right-only-differs`.
- **A missing child counted as 0.** Ask whether a missing child holds a value at all. Let them run `skew-right`.
- **Pushing a missing child, then reading its value.** Ask what comes off the stack after a node with one child. Let them run `two-zeros`.

## Prerequisites

- Binary trees: nodes with a left and a right child, either of which may be missing.
- A stack: the last item added is the first one taken.
