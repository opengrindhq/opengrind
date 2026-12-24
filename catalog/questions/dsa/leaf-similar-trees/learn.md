## Pattern

Turn each tree into a list with a depth-first walk, then compare the lists.

## Key insight

Only the leaves and their order decide the answer. A walk that finishes the left side of every node before its right side writes the leaves from left to right, at whatever depth they sit.

## Questions that lead there

1. Show `question`. The shapes differ. What does the answer depend on, and what can you ignore?
2. What would each tree leave behind if you kept only that?
3. How can you tell that a node is a leaf? What about 7 in the second tree?
4. Show `leaf-walk` at its start. After the root of the first tree, which side must be finished first, and why?
5. What has to be remembered while you work on the left side?
6. The top of the stack is taken next. So which child do you push first? Step through the first tree in `leaf-walk`.
7. When a leaf comes off the stack, where are the leaves to its left? Where are the ones to its right?
8. Step through the second tree. What do the two lists tell you?
9. Would a walk level by level write the same list? Show `by-level`, then step through it.

## Traps

- **Walking level by level.** Ask: "Which leaf of the first tree is written first?" Let them run `leaves-at-two-depths`.
- **Comparing only the number of leaves.** Ask: "Do the counts say what the leaves are?" Let them run `count-only-trap`.
- **Comparing every node.** Ask whether the other nodes change the leaves. Let them run `same-leaves-other-roots`.
- **Sorting the leaves or using a set.** Ask what happens to their order. Let them run `leaves-swapped`.
- **Counting a node with one child as a leaf.** Let them run `chain-to-single`.

## Prerequisites

- Binary trees: children, leaves, and the left and right sides.
- A stack: the last thing put on is the first one taken off.
- Comparing two lists for equality.
