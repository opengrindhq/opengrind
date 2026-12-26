## Pattern

Use the order of a search tree to settle a whole side with one look, then solve the same task on the other side.

## Key insight

If a node is at most the target, its whole left side is too, so only its right side can hold both kinds of value. A node above the target is the mirror image. Splitting the mixed side gives two pieces: the node hangs the piece of its own kind on that side, and passes the other piece up.

## Questions that lead there

1. Show `question`. Which values go in the first tree, and which in the second?
2. Take a node at most the target. What do you know about every value on its left? What about its right?
3. What is the matching rule for a node above the target?
4. Show `one-path`, then step through it. Before each step, ask which colour the node takes, which side goes with it, and where to look next.
5. Which links join two colours, and where do they lie? Why did the link from 4 to 5 survive?
6. Suppose someone has already split the mixed side for you. What two things do they hand you?
7. Which piece goes under your node, and on which side? What do you do with the other one?
8. What comes back from an empty side?
9. Show `fit-back`, then step through it. Before the step at 3, ask what will take the place of 6.
10. How many nodes does the walk look at, in a balanced tree and in a chain?

## Traps

- **Moving a whole subtree at once.** Ask: "The top node is small. Is everything under it small?" Let them run `straddle-trap`.
- **Rebuilding the parts from their values.** The search order is right, but the shape is not. Let them run `balanced-split`.
- **Putting a value equal to the target in the second tree.** The target itself belongs in the first. Let them run `single-equal`.
- **Not storing the piece that comes back.** The node keeps its old child, which belongs to the other tree. Let them run `limits-split`.
- **Cutting the link and forgetting the piece.** The node's side is left empty, and nodes are lost. Let them run `example-3`.
- **Handing back the two pieces in the wrong order.** The first tree comes first. Let them run `single-low`.

## Prerequisites

- Binary search trees: smaller values on the left, larger ones on the right.
- A function that calls itself on a smaller tree, and uses what comes back.
- Returning two values from one function.
