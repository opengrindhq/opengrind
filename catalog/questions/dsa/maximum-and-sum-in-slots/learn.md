## Pattern

Dynamic programming over fillings: place the numbers one at a time, and keep one best score for each way the slots can be filled.

## Key insight

The numbers still to come only care how many places are left in each slot, not which numbers took the others. So for each filling, the best score is enough. Each slot holds 0, 1 or 2 numbers, so nine slots have just 19,683 fillings.

## Questions that lead there

1. Show `question`. Why does the 7 score 1 in slot 1 and 2 in slot 2?
2. What if each number takes its best free slot? Show `best-slot-now`, then step through it. Which number should have given way?
3. How would you find the best total with no cleverness at all? Show `every-placement`, then step through it.
4. How fast does that tree grow with 18 numbers and 9 slots?
5. Look at the two orange boxes. What is the same below them?
6. Which of the two can you forget, and why is that safe? Show `same-room`.
7. So what must you remember about the numbers already placed? How many different answers can one slot give? And nine slots?
8. A new number arrives. Which boxes can it start from, and which box does each move reach? Show `one-box-per-filling`, then step through it.
9. Two moves reach the middle box. Which score stays?
10. How can one integer say how many numbers every slot holds? What does placing a number in slot 2 add to it?
11. Which box holds the answer? Is it always the one where every slot is full?

## Traps

- **Taking the best slot right now.** Ask: "Which number loses least by moving?" Let them run `greedy-trap`.
- **Numbering the slots from 0.** Ask: "What is any number AND 0?" Let them run `example-1`.
- **Placing one number twice.** Ask: "You read that box. Did this same number write it?" Let them run `one-number` with a single table.
- **Returning only the box for full slots.** Ask: "What if there are fewer numbers than places?" Let them run `example-2`.
- **Remembering only which slots are used.** A slot has two places, so used or not used isn't enough. Let them run `all-ones` with one place in each slot.

## Prerequisites

- Bitwise AND of two small integers.
- Trying every choice with recursion, and undoing a choice.
- Filling a table of best scores from earlier ones.
