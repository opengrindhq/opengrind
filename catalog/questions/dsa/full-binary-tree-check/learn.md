## Pattern

A depth-first walk over a tree with one small check at each node. The first node that fails decides the answer.

## Key insight

The rule is about each node's own two child slots, so each node can be judged alone. It fails exactly when one slot is filled and the other is empty. One failing node makes the answer false, and true needs every node to pass.

## Questions that lead there

1. Show `question`. Which node decides the answer here, and why?
2. How many children can a node have? Which of those counts are allowed?
3. How could one comparison of the two slots catch a lone left child and a lone right child together?
4. The root passes. What does that tell you about the nodes below it?
5. So every node needs a turn. Where can the ones that have to wait be kept?
6. Show `all-pass`, then step through it. Why does 6 get its turn, even though the walk goes to 9 first?
7. When the stack is empty, how do you know no node was missed?
8. Show `one-child`, then step through it. Why is it safe to stop before taking 4?
9. Show `left-side`, then step through it. What does this shortcut never ask?
10. Show `same-level`, then step through it. Does the rule say anything about how deep the leaves are?

## Traps

- **Checking the left side only.** Ask what happens when the only child is on the right. Let them run `two-right`.
- **Asking for leaves on one level.** Ask whether the rule mentions levels. Let them run `mixed-shape`.
- **Failing the leaves.** A check that wants two children everywhere turns every leaf away. Let them run `example-3`.
- **Stopping at the root.** Ask what the root's two children say about the nodes below. Let them run `example-2`.

## Prerequisites

- Binary trees: root, child, leaf, and a list with `null` for a missing child.
- A stack: add to the top, take from the top.
