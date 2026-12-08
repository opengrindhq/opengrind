## Pattern

Work through the list one block at a time, and join each finished block back onto the part before it.

## Key insight

A block can only be turned around once you know it is full, so check ahead first. Once it is reversed, its old first node is the new last node of the block, and that node must be linked to the start of the next block. A placeholder node in front of the head makes the first block the same as every other.

## Questions that lead there

1. How far ahead must you look before you know a block is full?
2. If the last block is short, what should happen to it?
3. After you reverse a block, which node is now at its front, and which is at its back?
4. What pointer do you need to remember between one block and the next?
5. Where should a block's new last node point once the next block is done?
6. How can you make the first block follow the same rule as all the others?

## Traps

- **Reversing the short tail.** Ask: "What should the last two nodes look like when k is 3 and there are only two of them?" Let them run `short-tail-trap`.
- **Counting the leftover wrong.** A block with exactly k - 1 nodes left over is still short. Ask how many nodes must be ahead before a block is full. Let them run `k-minus-one-tail`.
- **Losing the rest of the list.** When a block is relinked, the link to the next block can be dropped. Let them run `two-pairs-tail-one`.

## Prerequisites

- Reversing a linked list by changing `next` pointers.
- Keeping a pointer to the node before the one you are working on.
