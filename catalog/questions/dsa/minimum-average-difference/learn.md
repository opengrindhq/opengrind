## Pattern

Prefix sum in one variable: carry the left sum along, and subtract it from the total to get the right sum.

## Key insight

Every number is on the left or on the right, so the two sums always make the total. Moving one position along adds one number to the left sum. One subtraction then gives the right sum, and nothing is added up again.

## Questions that lead there

1. Show `question`. What are the two averages at this split, rounded down? How far apart are they?
2. At the last position, how many numbers are on the right? What average does the statement give that side?
3. How would you test every position with no cleverness? Show `both-sides`, then step through it.
4. How many additions is that for 100,000 numbers?
5. Compare one row of the grid with the next. Which number changes sides?
6. So how do you get the next left sum from the one you have?
7. You know the total of the whole list and the left sum. What is the right sum? Show `running-left`, then step through it.
8. The difference went up at position 1. Why can't you stop there?
9. Two positions have the same difference. Which one do you return? Show `last-position`, then step through it.

## Traps

- **Leaving out the last position.** Ask: "What is the average of a side with no numbers?" Let them run `two-elements-last-wins`.
- **Rounding to the nearest whole number.** Ask what 5 divided by 3 is, rounded down. Let them run `trap-floor-division`.
- **Letting a later tie win.** Ask what happens on an equal difference. Let them run `tie-break-earliest`.
- **Keeping the sums in 32 bits.** Ask how large the total can get in C++ or Java. Let them run `large-all-max`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a sum while you walk through a list.
- Division that rounds down.
