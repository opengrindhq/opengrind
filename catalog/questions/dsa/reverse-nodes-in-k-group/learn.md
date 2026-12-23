## Pattern

Reverse a linked list in place, one block at a time, with a placeholder node in front of the head.

## Key insight

Look `k` nodes ahead before changing any link, so a short block is never touched. Then turn the block with `prev` starting on the node after it. The block's old first node ends up last and already leads to the rest. Only one link is left to write: from the node before the block to its new first node.

## Questions that lead there

1. Show `question`. Which nodes move, and which stay?
2. If the values were in an array, how would you do it? Show `copy`, then step through it.
3. What does the array cost, and which nodes could you use instead of new ones?
4. In the list itself, how do you find out whether a block is full? When must you find out?
5. Show `blocks`, then step through it. Where does `group_prev` go after each block, and why there?
6. The first block has no node before it. What does the placeholder save you from?
7. Now one block. Its first node will be its last. Which node must it point to?
8. So where should `prev` start? Show `turn-block`, then step through the first block.
9. Once every link in the block is turned, which link is still wrong?
10. When the second block starts to turn, 1 still points to 3. When is that put right? Step through the second block.

## Traps

- **Turning the short tail.** Ask: "What should the last two nodes look like when k is 3 and only two are left?" Let them run `short-tail-trap`.
- **Being one off about a full block.** With exactly k minus one nodes left, the block is still short. Let them run `k-minus-one-tail`.
- **Starting prev on nothing.** The turned block then ends the list, and the rest is lost. Let them run `two-pairs-tail-one`.
- **Not hooking up the node before the block.** The second block turns, but the first block still points at the second block's old first node. Let them run `example-3`.
- **Returning the old head.** It is now the last node of the first block. Let them run `example-1`.

## Prerequisites

- Reversing a linked list by changing `next` links.
- Keeping a reference to the node before the one you are working on.
