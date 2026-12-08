## Pattern

Put every date on one line of days, then take the gap. Or walk from one date to the other, one day at a time, when the gap is small enough to walk.

## Key insight

A date becomes a count of days from a fixed start: all the full years before it, all the full months before it in its own year, and the day. The gap between two dates is then one subtraction. The leap years are the only hard part, and they change the count only for the years and months after them.

## Questions that lead there

1. If both dates are in the same year, what do you need to know to count the days between them?
2. What changes when the gap crosses a February?
3. How would you count the days in all the years before the year of a date?
4. Which years are leap years? Is every year divisible by four one of them?
5. If you subtract two counts, what sign do you get when the first date is later?

## Traps

- **The century rule.** Ask: "Is 2100 a leap year?" Let them run `century-trap`.
- **The order of the dates.** Ask: "What if the first date is the later one?" Let them run `reversed-order`.

## Prerequisites

- Working with a calendar: months, lengths and leap years.
- Integer division and remainders for the leap-year checks.
