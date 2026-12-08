## Pattern

A property of a tree's shape, read level by level, where the order of the empty spots matters.

## Key insight

Read the tree level by level, left to right, and mark each empty spot as you pass it. A complete tree has at most one run of empty spots, and it comes after every real node. So once an empty spot has been read, every later real node means the tree is not complete.

## Questions that lead there

1. What does a complete tree look like when you read it level by level?
2. Where can the first empty spot appear in a complete tree?
3. Once the first empty spot is passed, what can still be real?
4. How do you make sure the walk sees each empty spot, not just the real nodes?
5. Why is one flag enough to remember the empty spots?

## Traps

- **Requiring a perfect tree.** Ask: "Must the last level be full?" Let them run `missing-last-leaf`.
- **Checking each node on its own.** Ask: "Can a single node look fine while an earlier one on its level is missing a child?" Let them run `right-gap-trap`.
- **Stopping at the first gap.** Ask: "What is allowed after the first gap?" Let them run `right-only`.

## Prerequisites

- Walking a tree breadth-first with a queue.
- Recognising what a full level looks like.
- Basic reasoning about heap-style numbering, optional.
