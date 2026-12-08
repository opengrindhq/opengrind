## Pattern

Read once from left to right, keep a small count of what is still open, and decide each character from that count.

## Key insight

A bracket is on the edge of a block exactly when nothing is open outside it. One counter that rises on `(` and falls on `)` tells you that for every character.

## Questions that lead there

1. Take the string one block at a time. Which characters does each block lose?
2. How can you tell, from the characters alone, that a `(` starts a block?
3. Is it enough to look at only the first and last characters of the whole string? Try `pair-then-nest`.
4. What number could you carry along as you read, so you never recount?
5. When does that number tell you a `)` closes a block?

## Traps

- **Stripping the whole string.** Ask how many blocks the string has. Let them run `pair-then-nest`.
- **Stripping only the first block.** Ask what happens to the blocks after it. Let them run `nest-then-pair`.

## Prerequisites

- Reading a string with a loop.
- Keeping a running count and changing it up and down.
- Building an answer one character at a time.
