## Pattern

Binary lifting. The next pass depends only on who has the ball, so build long stretches out of short ones, and each walk out of a few stretches.

## Key insight

Two blocks in a row make one block twice as long. So from blocks of 1 we get blocks of 2, 4, 8 and so on, and the binary digits of `k + 1` say which ones a walk needs.

## Questions that lead there

1. Show `question`. If player 4 starts, who holds the ball, in order? How many holders is that for 5 passes?
2. How would you find the best start with no cleverness at all? Show `every-start`, then step through it.
3. What did the later walks repeat? How many passes is that for 100,000 players and 10 billion passes?
4. Show `cut-walk` up to the two blocks. What must you know about the first block to find where the second begins?
5. Now show the two halves. How would you get a block of 4 without walking it?
6. For each player, which two things should a block keep? Show `doubling`, then step through it. Before each row, ask for the last player's two cells.
7. Which of the lengths 1, 2 and 4 add up to 6? What does 6 look like in binary?
8. Show `add-blocks`, then step through it. Before each step, ask whether the digit takes a block, and at which player.
9. How many times do the blocks double when `k` is 10 billion?

## Traps

- **Counting passes, not holders.** Ask: "Who holds the ball before the first pass?" Leaving the starting player out of the count gives 3, not 5, on `example-1`.
- **Moving the ball before adding the score.** Ask: "Whose block are you reading now?" Let them run `all-to-zero`.
- **Doubling in place.** One loop that overwrites both lists reads blocks that are already doubled. Let them run `one-pass`.
- **Keeping the pass count in a 32-bit integer.** Ask how many passes there can be. Let them run `int-width-trap`.
- **Starting with the biggest number.** Ask whether player 3 is the best start in `one-pass`.

## Prerequisites

- Arrays where a value is used as an index.
- Binary numbers: 6 is 110, which means 4 + 2.
- 64-bit integers, and when a 32-bit one is too small.
