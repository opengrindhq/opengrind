## Pattern

Several sorted lists become one sorted list. Keep the front of each list in a heap, and always take the smallest front.

## Key insight

The front of a row is its first value not taken yet. Every row is sorted, so nothing left in a row is smaller than its front. So the smallest value left in the grid is always one of the n fronts. A heap finds it in about log n steps, and the next value of that row becomes the new front.

## Questions that lead there

1. Show `question`. Which value comes first in the answer, and which comes last?
2. What is the simplest way that always works? Show `joined-rows`, then step through it. Why can't we skip the sort?
3. In one row, which value not taken yet is the smallest? So where can the smallest value left in the grid be?
4. Show `smallest-front` before its first step. Which value is taken first? After that, what is the new front of that row?
5. Step through `smallest-front`. Why can no white value be smaller than all the blue ones?
6. When does the heap get smaller, and when are we finished?
7. How many items are in the heap at most? What does one step cost, and how many steps are there?
8. Is this faster than sorting everything? What does it save?

## Traps

- **Reading row by row.** Ask whether a new row can start lower than the last row ended. Let them run `scattered-3`.
- **Reading column by column.** It works on the first example by luck. Ask what the second value should be in `rising-square`, and let them run it.
- **Putting no new front in the heap.** Ask what the heap should hold after the smallest front is taken. Let them run `rows-interleave-2`.
- **Dropping a repeated value.** Ask how many times 1 should be in the answer. Let them run `example-3`.

## Prerequisites

- Merging two sorted lists.
- What a heap does: it hands back its smallest item quickly.
- Reading a grid by its row and column numbers.
