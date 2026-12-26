## Pattern

Walk a linked list one block at a time, reversing every other block in place.

## Key insight

A reversed block needs two joins. The last node of the finished part links to the block's new first node. The block's old first node is now its last, so it links to the rest. Keep one marker, `tail`, on the end of the finished part, and one walk is enough.

## Questions that lead there

1. Show `question`. Which blocks are reversed, and which are left alone? What about the short block at the end?
2. If the values were in an array, how would you do it? What would that cost?
3. The nodes are already in the list. When you reverse the first block, which links inside it change?
4. Show `relink`, then step through the first block. When 1 links back to nothing, what keeps the rest of the list from being lost?
5. All three nodes are turned, but the lower row still shows only 1. Which two links are missing?
6. The first block has no node before it. What does the placeholder save you from?
7. Step through the next block. No link changes, so why does `tail` move?
8. Only two nodes are left at the end. Are they reversed? Step on, and see where the block is joined.
9. What if we never step over a block? Show `every-block`, then step through it.
10. What if we reverse only full blocks? Show `short-left-alone`, then step through it.
11. How many times is each node handled, and what do we have to remember?

## Traps

- **Reversing every block.** Ask which blocks should be left alone. Let them run `alternation-trap`.
- **Leaving every short block alone.** Ask whose turn it is when the list runs out. Let them run `partial-tail-trap`.
- **Reversing every short block.** The last block may be one to leave alone. Let them run `short-skipped-tail`.
- **Turning k nodes without checking for the end.** Ask what happens when k is larger than the list. Let them run `short-list-trap`.
- **Not moving the tail marker while stepping over.** The next reversed block is then joined in the wrong place, and the block left alone is lost. Let them run `alternation-trap`.
- **Returning the old head.** It is now the last node of the first block. Let them run `example-1`.

## Prerequisites

- Following and changing `next` links in a singly linked list.
- Reversing a whole linked list in place.
