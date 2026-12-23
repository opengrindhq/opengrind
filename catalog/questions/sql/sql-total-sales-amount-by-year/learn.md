## Pattern

Adding up amounts by calendar year when one row is a range of dates that can run over a year end. The range is cut into one piece for each year first, and only then are the pieces grouped and added.

## Key insight

A row can go into only one group, so a period that holds days of three years must first become three rows. A list with one row for every year makes that possible: join each period to the years it reaches. Each piece starts on the later of the period's first day and the year's first day, and ends on the earlier of the two last days. Count both end days. After that the totals are plain sums.

## Questions that lead there

1. Look at sale 1. Which calendar years does it have days in? (picture: periods)
2. Suppose each period goes whole to the year it starts in. What does Ladder get for 2026, and what does it get for 2027? (picture: start-year)
3. We want a row for each calendar year. Which year can you not find in any of these dates, and how would you make the list instead? (picture: year-list)
4. Which years should sale 1 be joined to, and which rule picks them? What happens to sale 2 and the year 2027? (picture: reach)
5. Take sale 1 in 2026. The period starts on one date and the year on another. Which of the two starts the piece? What about in 2027? (picture: clip)
6. Now the other end: which date ends the piece in 2027, and which in 2028? (picture: clip)
7. Sale 2 starts and ends on the same day. What does last minus first give, and how many days was it on sale? (picture: days)
8. Someone finds the year's last day by adding 365 days to 1 January and going one back. Where does that land in 2028, and which sale loses a day? (picture: leap-end)
9. Every piece now lies in one year. What do you group by, and why does Drill get no row for 2027? (picture: totals)
10. Three days earn 0.333 each. What is the total if you round each day first, and if you round only the sum? (picture: round-last)

## Traps

- **Giving a whole period to its first year.** The first year grows, and the later years lose their days or get no row. Ask: "Which year should the days after 31 December go to?" Let them run `three-years-span`, or `skipped-year`, where Ladder has no row for 2027.
- **Leaving out the last day of a piece.** The difference of two dates is one less than the number of days. Ask: "How many days does a period from 9 May to 9 May hold?" Let them run `one-day-period`.
- **Treating every year as 365 days.** The last day of a leap year goes missing. Ask: "What date is 365 days after 1 January in a leap year?" Let them run `leap-year-end`.
- **Rounding each piece before adding.** The lost fractions add up. Ask: "What do three days at 0.333 add up to before any rounding?" Let them run `round-the-total`.

## Prerequisites

- Grouping rows and adding up a column.
- Joining two tables on a range, not only on equal values.
- A query that builds a list by adding one until it reaches a limit.
- Dates kept as text, and subtracting one date from another.
