## Pattern

Judge a node only after its children are settled, so each cut can cascade up.

## Key insight

A removal changes the leaves above it. If every node is judged after its children, one pass sees every cascade, with no need to repeat the walk.

## Questions that lead there

1. Which nodes can you remove right now? What changes once you remove one?
2. Could a parent become a target leaf because of a cut below it?
3. If you judge a parent too early, what do you miss?
4. Can you walk the tree so that every node is judged after the nodes below it?
5. Once a node is judged, what does its parent need to know?

## Traps

- **Cutting the leaves once.** A parent that becomes a target leaf must go too. Let them run `chain-of-targets`.
- **Keeping the root.** The root can be removed as well. Let them run `root-cascade`.
- **Judging a node before its children.** The cut below is missed. Let them run `zigzag-cascade`.

## Prerequisites

- Binary tree nodes with a left and a right child, and an empty child as `None` or `null`.
- A stack for walking a tree without recursion.
- Recognising a leaf: a node with no children at all.
