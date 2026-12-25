## Pattern

A difference array: mark each change where it happens, then keep a running total along the values.

## Key insight

The number of intervals covering a value changes only at an interval's start and just after its end. Mark those changes once, and the running total says how many intervals cover each value. From `left` on, a total of 0 is a gap.

## Questions that lead there

1. Show `question`. Which values do we have to check? Which interval covers 11?
2. If both ends of the range are covered, is everything between them covered?
3. How would you check the range without missing anything? Show `ask-each`, then step through it.
4. In that run, what did asking about 2 tell us that we didn't know from 1?
5. Move along one interval's row. At which values does something change?
6. What two marks would you write for the interval from 2 to 4, and where? Show `write-marks`, then step through it.
7. The next interval starts at 5. What does box 5 hold after both marks, and what does that number mean?
8. Now you have only the marks. How do you find how many intervals cover value 6? Work it out by hand, then show `sweep`.
9. Why does the sweep start at 1 when the check starts at 2?
10. What does the total look like at a gap? Show `sweep-gap`.
11. After an interval has ended, why does it no longer count in the total?

## Traps

- **Checking only the two ends.** Ask what could lie between two covered values. Let them run `gap-in-middle`.
- **Leaving out the end of an interval.** Ask whether the interval from 2 to 4 covers 4. Show the picture end-left-out, and let them run `touching-ranges`.
- **Starting the sweep at the left end.** Ask what happened to an interval that started earlier. Let them run `inner-slice`.
- **Calling a total of 0 a gap before the range begins.** Ask which values the question is about. Let them run `touching-ranges`.
- **Too few boxes.** Ask where the interval from 50 to 50 writes its −1. Let them run `top-cell`.

## Prerequisites

- Intervals that include both ends.
- A running total over a list.
