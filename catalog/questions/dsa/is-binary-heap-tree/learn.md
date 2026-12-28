## Pattern

A rule about a whole tree, checked by reading it level by level with the missing children included.

## Key insight

Read each missing child as a gap. In a complete tree every node comes before the first gap, so one node read after a gap settles the shape. In the same walk, each parent and child compared rules out a max-heap or a min-heap, and at least one kind must be left at the end.

## Questions that lead there

1. Show `question`. What two things must be true for this tree to be a heap?
2. Take one parent and one child. If the parent is larger, which kind of heap is now impossible?
3. What do you have to remember as you go through all the pairs? Show `two-kinds`, then step through it.
4. In that tree, 9 is larger than both of its children, and 5 is smaller than both of its own. Why isn't that good enough?
5. Suppose every pair fits a max-heap. Is the tree a heap? Show `order-only`, then step through it.
6. Read a complete tree one level at a time, left to right, empty spots too. What can come after the first empty spot?
7. What has to join the waiting line so that you read the empty spots? Show `node-after-gap`, then step through it.
8. Can one walk check both rules? Show `both-rules`, then step through it.
9. What should happen when a parent equals its child?

## Traps

- **Checking only the order.** Ask: "Every pair looks fine. Where is the empty spot?" Let them run `gap-trap`.
- **Leaving missing children out of the queue.** Ask: "When does your gap flag ever turn on?" Let them run `left-chain`.
- **Stopping at the first gap.** Ask: "What have you not read yet?" Let them run `example-2`.
- **Judging each parent on its own.** One parent larger than its children and another smaller is not a heap. Let them run `example-3`.
- **Letting equal values pass.** Ask: "Is 4 greater than 4? Is it less?" Let them run `equal-pair`.

## Prerequisites

- What a binary tree's levels are, and what a full level looks like.
- A queue: items join at the back and leave from the front.
- What a max-heap and a min-heap promise about a parent and its children.
