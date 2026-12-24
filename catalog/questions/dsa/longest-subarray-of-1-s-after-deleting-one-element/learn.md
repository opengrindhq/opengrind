## Pattern

Sliding window: keep the longest stretch with at most one 0 as its right end moves along the list.

## Key insight

Put the removed element back, and the best run is a stretch of the original list with at most one 0. So find the longest such stretch and take one off, because one element always goes.

## Questions that lead there

1. Show `question`. Which element would you remove here, and what does that do to the 1s around it?
2. How would you find the best removal with no cleverness? Show `every-removal`, then step through it.
3. Why does removing a 0 help here, when removing a 1 from the middle run hurts?
4. How much does each step read again? What is that for 100,000 elements?
5. Take the best run and put the removed element back. What does that stretch of the original list hold?
6. Could it hold two 0s? What would be left after removing one?
7. So what are we looking for, and how does its length give the answer?
8. A second 0 joins the window. Which end can fix it, and how far must it move? Show `window`, then step through it.
9. Could the left end ever need to go back?
10. What if the list has no 0 at all? Show `no-zero`, then step through it.
11. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Taking nothing off when there is no 0.** Ask: "Every element is a 1. What does the removal take away?" Let them run `all-ones-four`.
- **Letting two 0s in.** Ask: "How many 0s can you remove?" Let them run `two-zeros-apart`.
- **Forgetting to take one off at all.** Ask: "Is the removed element still in your count?" Let them run `single-one`.
- **Trying every removal.** It gives the right answer too slowly. Ask: "How many times is each element read?" Let them run `all-ones-large`.

## Prerequisites

- Walking a list with two indices.
- Counting matching items while moving through a list.
