## Pattern

Two pointers moving the same way over one string: one reads a digit, the other marks the end where the next block is written.

## Key insight

The digit at position i is the length of block i. Blocks alternate between 1s and 2s, so that one digit fixes the whole next block.

## Questions that lead there

1. Show `question`. Cut the digits into blocks and read out the lengths. What do they spell?
2. Suppose you add one digit at a time and cut everything into blocks again each time. What does that cost for 100,000 digits?
3. Which digit of the string tells you the length of the third block?
4. You know a block's length. How do you know whether it is made of 1s or 2s?
5. The string starts 1, 2, 2. Which blocks are already written, and which digit should you read first?
6. Show `grow`, then step through it. Before each step, ask: how long is the next block, and what is it made of?
7. Can the reading position ever catch up with the end? How many digits does a step use up, and how many does it add?
8. For n equal to 4, how many digits get written? Show `past-n`, then step through it.
9. Which digits should the count look at?

## Traps

- **Counting every digit written.** Ask: "How many digits do you have when you stop, and how many were asked for?" Let them run `block-cut-4`.
- **Starting to read at position 1.** Ask: "Is the block for that digit already in the string?" Let them run `seven-digits`.
- **Starting the new blocks with 2s.** Ask: "The string ends in 2, 2 at the start. What must the next block be made of?" Let them run `nine-digits`.

## Prerequisites

- Lists that grow at the end, and reading an item by its position.
- A loop that runs until a list is long enough.
