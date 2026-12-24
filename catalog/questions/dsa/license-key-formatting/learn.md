## Pattern

Clean the input first, then cut it into blocks from the end whose sizes are certain.

## Key insight

Only the first block may be short. So every block counted from the right end has exactly k characters, and the first block takes whatever is left.

## Questions that lead there

1. Show `question`. Do the old dashes tell us anything about the new ones?
2. There are 7 characters and k is 2. Which block has to be short, and which sizes are certain?
3. So where can you place a dash without knowing anything else? Show `insert`, then step through it.
4. How many characters were written to add each dash? What does that cost for 100,000 characters with k = 1?
5. Could you leave the string alone and cut the blocks out of it instead? Show `cut`, then step through it.
6. At each cut, how do you know the block must be full? When is it allowed not to be?
7. The blocks come out last one first. What do you do before joining them?
8. What would happen if you cut from the front? Show `cut-left`, then step through it.

## Traps

- **Cutting from the left.** Ask: "In abcde with k = 2, which block is short?" Let them run `left-first-trap`.
- **An empty first block.** Ask: "If you cut length % k characters first, how many is that when k divides the length?" Let them run `exact-multiple`.
- **Forgetting to uppercase.** Ask: "Which characters change besides the dashes?" Let them run `mixed-case`.

## Prerequisites

- Strings: removing characters, changing case, taking a slice.
- Reversing a list and joining it with a separator.
