## Pattern

Binary search on the answer. Guess a value, count the cells at most that guess, and let the count rule out one side.

## Key insight

The k-th smallest is the first value with at least k cells at or below it. A bigger value never counts fewer cells, so one count settles a whole side. The sorted rows and columns make that count one walk from the top right corner.

## Questions that lead there

1. Show `question`. What is the fifth smallest value, and how did you find it?
2. How would you do it with no cleverness? Show `sort-cells`, then step through it. What does the list cost in memory?
3. In one row, which cell not taken yet is the smallest? So where can the smallest cell left in the grid be?
4. Show `merge-rows`, then step through it. How many cells does the heap hold? How many steps does it take when k is near n × n?
5. Now guess the answer instead of finding its cell. How many cells are 7 or less? What does that say about the fifth smallest?
6. Show `one-count` up to the grid. The top right cell is too big. What else is too big? Now step through the rows.
7. Show `count-grows`. Can a bigger guess ever count fewer cells? Which guess is the answer?
8. The count at 7 is exactly k. Why isn't 7 the answer?
9. Which guess would you try first, and what would it rule out? Show `halve-values`, then step through it.

## Traps

- **Counting each value once.** Ask how many places the number 5 takes. Let them run `all-equal-grid`.
- **Not putting the next cell in the heap.** Ask which cell could be the smallest after the first is taken. Let them run `negative-grid`.
- **Stopping when the count equals k.** Ask whether any cell holds that guess. Let them run `example-4`.
- **Counting the cells below the guess, not at most it.** Ask whether 6 should count itself. Let them run `example-4` that way: it returns 7.
- **Rounding the middle toward zero.** In some languages, half of -5 rounds to -2. Ask what happens when lo is -3 and hi is -2. Let them run `negative-grid`.

## Prerequisites

- Binary search on a sorted list.
- What a min-heap gives back, for the second approach.
- What a place in order means when values repeat.
