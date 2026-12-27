## Pattern

A difference array to apply many ranges, then a tally added up from the top to answer many "at least" questions.

## Key insight

Between the two ends of a range, nothing changes from one box to the next, so two marks describe it. And a box with at least x coins has exactly x or at least x + 1, so each count is one addition away from the one above it.

## Questions that lead there

1. Show `question`. How many coins does box 2 end with? How many boxes hold at least 2?
2. How would you do it with no cleverness at all? Show `fill-every-box`, then step through it.
3. How would you answer the queries from there? Step through `check-every-box`. What does each query do again?
4. There can be 100,000 boxes, ranges and queries. Which two parts of this are too slow?
5. Take one range and read the row from left to right. At which boxes does it make a difference from the box before?
6. So what two marks would you write for one range, and where? Show `two-marks`, then step through it.
7. Why is there a spare box after the last one?
8. Now you have only the marks. How do you find the coins in each box? Work out boxes 0 to 3 by hand.
9. Does a query need to know which boxes hold 2 coins? What is enough to keep? Show `walk-and-tally` to check.
10. The tally says how many boxes hold exactly 2. How would you get at least 2, if you already knew at least 3?
11. So in which order should the row be filled? Show `count-from-top`, then step through it.
12. What does one query cost now, and what if it asks for more coins than there are ranges? Show `look-up`.

## Traps

- **Answering with the tally itself.** Ask whether a box with 3 coins counts for a query of 1. Let them run `nested-ladder`.
- **Taking the coin away at the last box of the range.** Ask whether that box still gets the coin. Let them run `example-3`.
- **Setting a mark instead of adding to it.** Several ranges can start or stop at the same box. Let them run `all-equal-stack`.
- **No spare box for the marks.** Ask where a range that reaches the last box stops. Let them run `full-once`.
- **Sizing the tally by the number of boxes.** Ask how many coins one box can hold. Let them run `more-ops-than-boxes`.
- **Reading past the end for a huge query.** Ask what the most coins any box can hold is. Let them run `queries-past-max`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
- Counting how often each value appears, with an array of counts.
