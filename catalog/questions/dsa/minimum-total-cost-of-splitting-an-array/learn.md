## Pattern

Cut a list into pieces at the least cost. Solve every beginning of the list, then try every last piece.

## Key insight

Once the last piece is fixed, only the cheapest cost of the values before it matters. Growing the piece by one value updates its price in constant time.

## Questions that lead there

1. Show `question`. If the whole list is one piece, which values count, and what is the price?
2. What does one more cut cost you? What can it save?
3. How would you find the answer with no cleverness? Show `every-cut`, then step through it.
4. How many ways is that for 1000 values?
5. In the bottom row, what do all the ways have in common? What is the only thing that differs?
6. So what do you need to know about the values before the last piece?
7. If you store that for every beginning of the list, what does the total for one last piece look like?
8. A piece grows by one value. How many more values count if it is new to the piece? If it is the second copy? The third?
9. Show `grow`, then step through it. At each step, what was paid before, and what does the piece add? Which box is offered the total?
10. Why is the box for the values before a new start already final?

## Traps

- **Adding 2 for a repeated value and nothing for later copies.** Ask how many values count when one appears three times. Let them run `triple-trap`.
- **Adding 1 for the second copy.** The first copy starts to count too. Let them run `example-1`.
- **Counting repeats across the whole list.** A value only counts if it repeats inside its own piece. Let them run `example-2`.
- **Keeping the counts from the last start.** Each new start needs empty counts. Let them run `example-4`.
- **Cutting whenever a value repeats.** When k is large, keeping the repeats is cheaper. Let them run `example-3`.

## Prerequisites

- Counting values in a list.
- Filling a list from left to right using earlier entries.
