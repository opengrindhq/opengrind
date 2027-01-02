## Pattern

Cut the input into blocks of equal size and handle each block by itself. The remainder after dividing by 26 turns any sum back into a letter.

## Key insight

A block's letter depends only on that block's letters, so each block starts its own sum at 0. After z the count goes on from a again, so taking 26 off a sum never changes its letter.

## Questions that lead there

1. Show `question`. How many letters does the answer have, and why?
2. Work out the first block by hand. What is its sum, and which letter is that?
3. Counting from 0, which block holds the letter at position `i`?
4. What if you searched the whole string for each block's letters? Show `scan-per-block`, then step through it. How many of the letters read were used?
5. Where are a block's letters, compared with the block before it?
6. So how many times does the string need to be read?
7. Show `block-sums` and stop at step 2. The next letter starts a new block. What should its sum start from?
8. Step on to the sum of 35. There is no letter with the value 35. Which letter is it, and why does taking 26 off give the same one?
9. What would the code do with a sum of 100? How does the remainder save you from taking 26 off again and again?

## Traps

- **One sum for the whole string.** The first letter still comes out right. Let them run `reset-trap` and ask what the second block started from.
- **Counting a as 1.** Ask what a block with just the letter a should give. Let them run `one-letter`.
- **Forgetting the remainder.** A sum of 26 has no letter of its own. Let them run `sum-to-twenty-six`.
- **Dividing by 25.** The values end at 25, but there are 26 of them. Let them run `example-2`, where the sum is exactly 25.

## Prerequisites

- Loops over a string by position.
- Turning a letter into a number and back.
- The remainder of a division.
