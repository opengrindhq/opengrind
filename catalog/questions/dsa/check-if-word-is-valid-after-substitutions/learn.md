## Pattern

Matching letters with a stack, so each block is removed the moment it closes.

## Key insight

A block can only close on its last letter. At that moment the three entries on top of the stack are the block, if it is there. Any blocks inside it have already been removed, so one left-to-right pass finds every block.

## Questions that lead there

1. Which letter can start a valid word? Which letter must end a block?
2. If you insert abc inside an existing block, what does the word look like?
3. Once you read a c, what do you need to look back at to decide whether a block just closed?
4. What happens to the letters of a block once it closes? Do they still matter?
5. What must be true of the stack at the end of a valid word?

## Traps

- **Removing only one block.** Ask whether a valid word can hold two blocks. Let them run `two-blocks`.
- **Counting letters.** Equal counts are not enough. Let them run `counts-only`.
- **Removing blocks in passes.** Ask how many passes a word like `nested-large` needs, and what that costs.

## Prerequisites

- Stacks: push, pop, and reading the top entries.
- Matching brackets from left to right.
