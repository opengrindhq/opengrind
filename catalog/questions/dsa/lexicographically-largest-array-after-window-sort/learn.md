## Pattern

Greedy choice by first difference: score each choice by the first position it changes, and build only the winner.

## Key insight

Sorting a block never makes the array larger. It changes nothing, or it lowers the first position it changes. So pick the block whose first change comes latest.

## Questions that lead there

1. Show `question`. What can happen to the first number of a block when we sort it?
2. How would you find the answer with no cleverness at all? Show `every-block`, then step through it.
3. In each step, which single position decided the winner?
4. Look at one block that isn't in order. At the first position that changes, does the number go up or down? Why?
5. So can sorting ever make the array larger? What is the best we can hope for?
6. Which numbers at the front of a block stay where they are?
7. One block first changes position 2, another position 4. Which result is larger? Show `longest-front`, then step through it.
8. Two blocks first change the same position. Which one do you keep, and why?
9. What if a block is already in order? Show `already-in-order`, then step through it.
10. Scan a block from right to left. What must you remember to find its first change?

## Traps

- **Always sorting the last block.** It seems safest, because it leaves the most in front of it alone. Ask what it does when an earlier block is already in order. Let them run `largest-minimum-trap`.
- **Keeping the later block on a tie.** It sorts one place further for nothing. Let them run `example-4`.
- **Picking the block with the largest minimum.** Ask what that minimum is put in front of. Let them run `largest-minimum-trap`.
- **Comparing only the sorted blocks.** Two results must be compared as whole arrays. Let them run `example-2`.
- **Stopping the loop one start early.** The last block fits exactly at the end. Let them run `falling-row`.

## Prerequisites

- Comparing two arrays at the first position where they differ.
- Scanning a list while remembering the smallest number so far.
