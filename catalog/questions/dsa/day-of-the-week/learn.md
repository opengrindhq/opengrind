## Pattern

Count from a date you know, and keep only the remainder after dividing by the length of the cycle.

## Key insight

A week repeats every seven days, so only the days past whole weeks matter. A year of 365 days moves the weekday by one, and a leap year by two. If the year starts in March, the leap day comes last and each month needs only one fixed offset.

## Questions that lead there

1. Show `question`. If you knew the weekday of one date, how would you find this one?
2. What weekday is it 7 days after a Friday? And 365 days after?
3. Show `years`, then step through it. Before each step, ask how far the blue box will move.
4. Show `months` and step through it. Why does February move the weekday by one here?
5. Is 2100 a leap year? Is 2000? Show `century` and step through it.
6. How many passes does the loop over the years make for a date in 2100? Which numbers could you work out without a loop?
7. Where in the year does the leap day fall? Which month would you start the year with, so that it comes last?
8. Show `march-year`. Which year does January 2024 belong to now? Then ask how each offset follows from the one above it.
9. Show `one-sum` and step through it. Which part changes from one day to the next? What happens to the remainder?
10. Show the first stage of `january`. Which parts of the sum are too high, and why?

## Traps

- **Making every fourth year a leap year.** Ask how many days February 2100 has. Let them run `century-trap`: the rule gives Tuesday, not Monday.
- **Keeping the year as it is for January and February.** Ask whether the leap day of 2000 has come yet on 1 January. Let them run `january-trap`: it gives Monday, not Saturday.
- **Adding the day itself after the loops.** The 1st is 0 days after the 1st, so add one less than the day. Let them run `first-day`, which must give Friday.

## Prerequisites

- Remainders after division.
- Which years are leap years.
- Loops over a range of numbers.
