## Pattern

Greedy with a local choice: fix which positions are low, and each low position then has its own smallest drop.

## Key insight

Lowering a peak never helps, so the peaks stay as they are. Each low element must end at least 1 below its smaller neighbour, which one subtraction gives.

## Questions that lead there

1. Show `question`. Which of these piles could be the low ones in a finished zigzag? How many patterns are there?
2. Pick the pattern with the even piles low. Which green piles are already fine, and which aren't?
3. A low pile isn't below the peak beside it. Would lowering the peak help?
4. So which piles do we ever lower? Show `one-square`, then step through it.
5. Why does the second pattern start from the original piles again?
6. What happens to the number of steps when the values are in the billions?
7. Show `peaks-stay` up to the drop. Could you have said where the middle pile stops before making any move?
8. Show the last stage. What did lowering the peak cost?
9. Write the drop for one low pile as a subtraction. What if the pile is already low enough?
10. Show `one-subtraction`, then step through it. Why can we add the drops without checking them against each other?

## Traps

- **Trying only one pattern.** Ask: "What if the array is already zigzag the other way?" Let them run `odd-lows-trap`.
- **Stopping level with the neighbour.** Ask whether 3 is strictly less than 3. Let them run `three-equal`.
- **Looking at one neighbour only.** With only the left one checked, `falling-run` returns 0. Ask what the element on the right needs.
- **Adding a negative drop.** Ask what a pile that is already low enough should add. Let them run `already-zigzag`.
- **Reusing the lowered array for the second pattern.** Ask which array the second pattern should start from. Let them run `odd-lows-cheaper`.

## Prerequisites

- Walking an array by index, including every second index.
- The smaller of two numbers, and care at the two ends.
