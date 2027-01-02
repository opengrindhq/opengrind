## Pattern

A greedy pass with a max-heap: pay for each clash as it appears, and keep what a later clash could still move.

## Key insight

When a number is below the largest kept one, the two must meet somewhere in between. The price is the gap, wherever they meet. So pay it now, and keep the lower value twice, because a later, lower number would move both.

## Questions that lead there

1. Show `question`. For the array to never go down, which neighbours are in the wrong order?
2. Take one direction. If you know the cost for each level the last number could be on, what does the next number need?
3. What are the two choices for one cell? Show `every-level`, then step through it.
4. How many cells is that for 100,000 numbers and 20,000 different values?
5. Look at only the first two numbers. Where could they meet, and what does each choice cost? Show `meeting`, one stage at a time.
6. With several numbers kept, which one should the new number be paired with? Do the others have to move?
7. After the two meet, a still lower number arrives. How many of them must move?
8. So what goes into the heap, and what comes out? Show `pay-the-gap`, then step through the first pass.
9. How can the same code handle the other direction? Step through the second pass.

## Traps

- **Checking one direction only.** Let them run `decreasing`: the array is already fine, but one pass charges 10.
- **Keeping the current number only once after a clash.** Ask how many numbers now sit at that level. Let them run `example-4`.
- **Always moving the later number.** Ask whether one odd number early on should drag all the others. Let them run `spike`.
- **Reading the heap as the final array.** It holds what later clashes could still move. The total is the answer, and the final values are never chosen.

## Prerequisites

- A heap: adding an item, reading the largest, and taking it out.
- Filling a table one row at a time.
