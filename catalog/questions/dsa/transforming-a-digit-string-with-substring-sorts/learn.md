## Pattern

Greedy, building the target from left to right, with one queue of positions for each digit.

## Key insight

Sorting never puts a bigger digit in front of a smaller one. So a digit can only move left past bigger digits, and a smaller digit that still waits in front of it blocks it for good.

## Questions that lead there

1. Show `question`. You sort a piece that holds a 5 and then a 3. Which one is in front afterwards?
2. Now the piece holds a 3 and then a 5. Can any sort put the 5 in front? Show `one-sort`, one board at a time.
3. So which digits can a digit get past on its way left?
4. Which sort moves a digit past one bigger neighbour, and changes nothing else?
5. How would you build t from left to right with that move? Show `slide`, then step through it.
6. What happens when the digit in front is smaller? Show `stuck`, then step through it.
7. How much work is that for 100,000 digits? What does each step scan again?
8. Does sliding a digit out change the order of the digits that still wait? So do we have to move anything at all?
9. t needs a 3 and two copies wait. Which one do you take, and why?
10. Where can a smaller digit stand without blocking? Which of its copies do you have to look at? Show `lists`, then step through it.
11. Which single position gives the answer false on the second example? Show `blocked`, then step through it.
12. Once a digit has been placed, can it still block a later one? Show `placed-blocks`, then step through it.

## Traps

- **Letting placed digits block.** Ask: "Where is that 0 now? Does the 2 still have to pass it?" Let them run `placed-digits-trap`.
- **Only comparing how many of each digit there are.** Ask: "Both strings hold two 1s and two 2s. Can the 2 get to the front?" Let them run `repeat-digits`.
- **Comparing with bigger digits instead of smaller ones.** Ask: "Which of the two is a sort allowed to move to the front?" Let them run `example-1`.
- **Forgetting that a digit may have no copy left.** Ask: "Where in s is the 8?" Let them run `single-digit-mismatch`.
- **Swapping the needed digit into place when sliding.** The digits it passes must keep their order. Ask: "After the 2 moves, is the 5 still in front of the 3?" Let them run `example-4`.

## Prerequisites

- Reading a string by position.
- Lists of positions, and a counter for how many of each are used.
