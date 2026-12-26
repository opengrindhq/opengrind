## Pattern

Walk two trees of the same shape at once, one place at a time. A place in one tree tells you the node in the other.

## Key insight

The clone has the same shape, so make every turn in both trees at the same moment. The two nodes in hand always share a place. When the original's node is the target, the clone's node is the answer.

## Questions that lead there

1. Show `question`. You hold the target in the original. What do the two trees share that could lead you to its place in the clone?
2. You could search the clone for the target's value. When does that work, and what would break it?
3. Say you know the turns from the root to the target. How do they help in the clone?
4. Could you make those turns in both trees at the same moment? What do you hold when you reach the target?
5. At a node with two children you can only go one way now. Where do you keep the other side? Show `pair-walk`, then step through it.
6. In `pair-walk`, what happens when the walk takes a place with no node?
7. What if we went right only when there is no left child? Show `one-branch`, then step through it.
8. How many times is each node taken? How many pairs can wait at once?

## Traps

- **Following one branch.** Ask what happens to the right child when there is a left child too. Let them run `trap-left-first`.
- **Returning the original's node.** Ask which tree the answer has to belong to. Let them run `root-target`.
- **Reading from a missing child.** Ask what a pair holds when a node has no child there, and what the code reads next. Let them run `inner-node-two-kids`.
- **Comparing values.** It passes here, because every value is different. Ask what happens if two nodes both hold 7. No test can catch this one.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- A stack: a pile where the last thing added is the first taken off.
- The difference between the same object and an equal value.
