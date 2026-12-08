## Pattern

Adding up amounts per calendar year when each row is a period that can run across a year end.

## Key insight

A period is cut at each 31 December. Each piece is counted in its own year, and both of its end days count. Once every piece is right, the totals are only sums.

## Questions that lead there

1. In the example, which days of the Ladder periods fall in 2026, and what is the total?
2. Take a period from 20 November 2025 to 10 February 2027. How many of its days fall in 2025?
3. If you subtract the first day from the last day of that period, what do you get, and is it the number of days?
4. Your count from question three is one short. Which day did it leave out?
5. How do you find every calendar year that a period reaches, not only the year it starts in?
6. A period from 30 December 2026 to 2 January 2027 has days in two years. How would you credit each day to the right year?
7. In a leap year, where does the year really end? Would adding 365 days to 1 January give the same last day?

## Traps

- **Giving a whole period to its first year.** The first year grows, and the later years lose their days. Ask: What happens to the days of a period that run into the next year? Let them run `three-years-span`.
- **Leaving out the last day of a period.** Each count comes out one short. Ask: How many days does a period from 9 May to 9 May hold? Let them run `one-day-period`.
- **Treating every year as 365 days.** The last day of a leap year goes missing. Ask: Where does 2028 really end, and what does 1 January plus 365 days give? Let them run `leap-year-end`.
- **Forgetting the second year of a period that crosses 31 December.** The later year is never reported. Ask: Does the period from 30 December to 2 January show up in the next year? Let them run `gap-and-year-end`.

## Prerequisites

- Adding and subtracting dates stored as text.
- Grouping rows and adding up a column.
- Seeing that a date range can cross a year boundary.
- Knowing that a leap year has one more day in February.
