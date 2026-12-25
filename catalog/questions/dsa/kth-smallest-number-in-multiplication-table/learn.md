## Pattern

Binary search on the answer. Guess a value, count the cells at most that guess, and let the count rule out one side.

## Key insight

The k-th smallest is the first value with at least k cells at or below it. A bigger value never counts fewer cells, so one count settles a whole side. Row i goes up in jumps of i, so one division counts it.

## Questions that lead there

1. Show `question`. What is the ninth smallest number, and how did you find it?
2. The largest grid has 30,000 rows and 30,000 columns. Could you write it out and sort it?
3. Now guess the answer instead of finding its cell. In row 3, how many cells are 10 or less? Can you tell without reading the row?
4. Row 1 has only 5 cells. What does 10 divided by 1 get wrong? Show `one-count`, then step through it.
5. The count for 10 is 15. What does that say about the ninth smallest?
6. What is the simplest way to use these counts? Show `each-value`, then step through it. How many counts could that take?
7. Can a bigger guess ever count fewer cells? Show `count-grows`. Which guess is the answer?
8. Which guess would you try first, and what would it rule out? Show `halve-values`, then step through it.
9. No cell holds 7. Why can the search never return a number like that?

## Traps

- **Capping each row at m.** Ask how many cells one row has. Let them run `wide-table-trap`.
- **Leaving out the cap.** Ask how many cells row 1 can give when the guess is large. Let them run `two-by-two-largest`: it returns 3.
- **Asking for more than k cells.** Ask how many cells must be at most the smallest number. Let them run `two-by-two-smallest`.
- **Moving lo onto mid.** Ask what mid is when lo is 4 and hi is 5. The loop never ends. Let them run `one-row`.
- **Starting hi at the larger of m and n.** Ask what the last cell holds. Let them run `two-by-two-largest`: it returns 2.

## Prerequisites

- Binary search on a sorted list.
- Division that rounds down, and what it counts.
- What a place in order means when values repeat.
