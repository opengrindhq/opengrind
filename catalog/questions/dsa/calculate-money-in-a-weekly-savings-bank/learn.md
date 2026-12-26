## Pattern

An arithmetic series, a sum of numbers that rise by the same step, that starts again every seven days. Add the full weeks in one step, then the leftover days.

## Key insight

Every full week puts in exactly 7 more than the week before, because each of its seven days puts in 1 more. So the full weeks need one formula, and only the days after them need another.

## Questions that lead there

1. Show `question`. What goes in on day 9? What about day 15?
2. For any day, which two counts tell you what it puts in?
3. Show `day-by-day`, then step through it. Before day 8, ask what that day puts in.
4. Show `restart`, then step through it. What did this version forget?
5. How many steps does the loop take for 1,000 days? What if there were a billion?
6. Show `seven-more`, one week at a time. How much more does week 2 put in than week 1? Why is it the same for week 3 and week 2?
7. What does week 10 put in, without adding up its days?
8. Show `sevens`, one part at a time. How many extra sevens do four full weeks have?
9. Show `by-formula`, with only its days. How many full weeks are in 18 days, and how many days are left over?
10. Show the rest of `by-formula`, one part at a time. What does the first leftover day put in, and how do the others climb?

## Traps

- **Starting every week at 1.** Ask what the first day of week 2 puts in. Let them run `restart-trap`.
- **Never dropping back.** Ask whether day 8 puts in 8. Let them run `week-boundary`.
- **Starting the leftover days too low.** Their first amount is the number of full weeks plus 1. Let them run `example-2`, where forgetting the 1 gives 65.
- **Counting weeks from 1 in the loop.** Then day 1 puts in 2. Let them run `one-day`.

## Prerequisites

- Whole-number division and remainders.
- Adding up 0, 1, 2 and so on up to a number.
