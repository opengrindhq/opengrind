## Pattern

Cut a number into blocks of the same size, handle every block with one small routine, then join the results.

## Key insight

Every block of three digits is spelled the same way. Its place decides only the scale word after it, and a block of zeros says nothing at all.

## Questions that lead there

1. Show `question`. Which words come from the 1, and which from the 5?
2. How would you say 7? Then 21, then 105, then 580? Which digit gives each word?
3. Say 15 aloud. How many words is it, and which digits did you read to choose it?
4. So what cases do the last two digits have? Show `one-block`, then step through it.
5. Now say 1013000245 aloud. Where do you pause? What do you say at each pause?
6. Could one routine spell every block, wherever it sits?
7. How do you cut off the first block with a division? What does the remainder hold?
8. What should the block 000 add to the answer? Show `by-blocks`, then step through it.
9. If every block of zeros is silent, what happens when the number is 0?

## Traps

- **Teens read as a ten and a unit.** Ask how you would say fifteen. Let them run `teen-trap`.
- **Adding "And".** Ask which words the rules allow after a hundred. Let them run `and-trap`.
- **A stray scale word.** Ask what the thousands block of a million is, and what it should say. Let them run `one-million`.
- **An empty string for zero.** Ask which block speaks when the number is 0. Let them run `zero-only`.

## Prerequisites

- Integer division and remainders.
- Building a list of words and joining it with spaces.
