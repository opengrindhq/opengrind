## Pattern

Walk a linked list in blocks, reversing every other block and stepping over the rest.

## Key insight

Reversing a block only needs a few pointers: the node before it, the block's first node, and the node after it. Once a block is reversed, its old first node becomes its last, so the rest of the list can be attached there. Keep one pointer to the end of the finished part, and the walk never loses the list.

## Questions that lead there

1. If you reverse the first block, what happens to the link from its last node to the rest of the list?
2. Which node should the reversed block be attached to?
3. After a reversed block, how do you reach the first node of the next block without losing track of the list?
4. What should happen to the last block when the list does not divide evenly?
5. Does a block that is left alone need any pointer changes at all?

## Traps

- **Reversing every block.** Ask: which blocks should be left alone? Let them run `alternation-trap`.
- **Leaving a short last block alone.** Ask what the rule says about a block with fewer than k nodes. Let them run `partial-tail-trap`.
- **Assuming k fits in the list.** Ask what happens when k is bigger than the number of nodes. Let them run `short-list-trap`.
- **Forgetting that k = 1 changes nothing.** Ask what one-node blocks look like after reversal. Let them run `k-one-keeps-order`.

## Prerequisites

- Singly linked lists and following `next` pointers.
- Reversing a linked list in place.
- Keeping a tail pointer while building a list.
