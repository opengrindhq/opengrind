## Pattern

Dynamic programming over the endings of a string, with the longest common prefix of every two endings to test each block in one look.

## Key insight

A deletion from the front always leaves an ending of the string, so there is one answer to find for each place. A block works exactly when the string reads the same from where it starts and from right after it, for at least the block's length.

## Questions that lead there

1. Show `question`. Which blocks can you delete from the front here, and what does each leave?
2. How would you find the most operations with no cleverness at all? Show `every-block`, then step through it.
3. In the second branch, which boxes have you seen before?
4. After any number of deletions, what can the string that is left look like? How many different ones are there?
5. If you knew the answer for every later place, how would you get the answer for this one?
6. So in which order should you go through the places?
7. What does it cost to test one block letter by letter? And all of them?
8. Two places hold the same letter. What do you need to know to say how long the match from there is? Show `matches`, then step through it.
9. A block of three starts at place `i`. Which count tells you whether it can be deleted, and how big must it be?
10. Put the two together. Show `best-from-the-back`, then step through it.
11. Could you skip the comparing, and always take the shortest block? Show `shortest-first`.

## Traps

- **Always deleting the longest block.** Ask: "How many operations are left for what remains?" Let them run `four-same`.
- **Always deleting the shortest block.** Ask whether more letters left always means more operations left. Let them run `short-block-trap`.
- **Checking only that the first letters match.** A block of three needs three matching letters. Let them run `short-block-trap`.
- **Asking for a match of exactly the block's length.** A longer match still repeats the block. Let them run `four-same`.
- **Not counting the last operation.** Deleting everything left is an operation too, so every place starts at one. Let them run `single-letter`.

## Prerequisites

- Recursion, and saving an answer so it isn't worked out twice.
- Filling a table from smaller answers.
