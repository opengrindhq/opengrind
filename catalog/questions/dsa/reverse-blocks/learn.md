## Pattern

Reverse a linked list block by block, by changing links, with a placeholder node in front of the head.

## Key insight

Count the nodes that are really there, then reverse exactly that many. The block's first node will end up last, so it links to the node after the block. One more link, from the node before the block to its new first node, joins it back on.

## Questions that lead there

1. Show `question`. Which nodes does each size take? What happens to the size of 1?
2. If the values were in an array, how would you do it? What would that cost?
3. In the list, how do you find where a block ends? What can go wrong before you get there?
4. So what do you count, and when? Show `blocks`, then step through it.
5. The size was 4 and the count was 2. Which of the two numbers should the reversal use?
6. The first block has no node before it. What does the placeholder save you from?
7. Now one block. Its first node will be its last. Which node must it link to?
8. So where should `rev_prev` start? Show `links`, then step through the first block.
9. Every node in the block is turned. Which link is still wrong?
10. Where does `prev` go next, and why there? Step through the second block.
11. What if the sizes run out before the nodes? Show `sizes-run-out`, then step through it.
12. What if you reversed only the blocks that fit in full? Show `skip-short`, then step through it.

## Traps

- **Leaving the short last block alone.** Show the picture of full blocks only. Ask: "What does the rule say about the nodes that are left?" Let them run `short-tail-trap`.
- **Reversing the nodes no size asks for.** Only a size makes a block. Let them run `example-3`.
- **Starting the reversal on nothing.** The first turned block then ends the list, and the rest is lost. Let them run `example-1`.
- **Moving to the wrong node after a block.** The new front is not the end of the block. The old first node is. Let them run `rising-blocks`.
- **Returning the old head.** It is now the last node of the first block. Let them run `whole-list-one-block`.

## Prerequisites

- Reversing a linked list by changing `next` links.
- Keeping hold of the node before the one you are working on.
