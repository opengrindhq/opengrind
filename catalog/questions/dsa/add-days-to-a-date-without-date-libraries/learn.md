## Pattern

Turn the date into one number, add to that number, then turn it back by taking off the largest pieces first.

## Key insight

A date is a position in its year. If the position is past the end of the year, take off the whole year and count from the next 1 January. Months work the same way. Any 400 years in a row hold 146,097 days, so one division skips all of those whole cycles first.

## Questions that lead there

1. Show `question`. How would you find the new date with a wall calendar?
2. Show `one-day` and step through it. Before each step, ask which number changes next.
3. How many rounds is that for a billion days? Which of them feel wasted?
4. Which position in its year does 15 June 2020 have? What happens to that number when we add 1,000 days?
5. Show `years` and step through it. Before each step, ask whether the position fits in this year.
6. Why do we land on the same date after taking a year off?
7. The year is found. How would you find the month? Show `months` and step through it.
8. Is 2100 a leap year? Show `century` and step through it.
9. How many years would you take off for a billion days? After how many years does the leap year rule repeat?
10. Show `cycle` and step through it. Let them say each part of the sum first.

## Traps

- **Making every year divisible by 4 a leap year.** Ask how many days February 2100 has. Let them run `century-trap`: the rule gives 29 February, not 1 March.
- **Taking a year off when the position equals its length.** Ask which day has position 366 in the year 2000. Let them run `across-2000`: the year goes up to 2001 and the day becomes 0.
- **Starting the position at 0.** Ask which position 1 January has. If it is 0, `first-day` gives day 1 instead of day 2, unless 1 is added back at the end.
- **Taking off years with no skip first.** It is correct, but `far-future` then takes about 2.7 million rounds instead of about 300.

## Prerequisites

- The lengths of the months, and which years are leap years.
- Division that rounds down, and what is left over.
- Loops that stop on a condition.
