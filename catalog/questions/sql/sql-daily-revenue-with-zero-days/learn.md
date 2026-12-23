## Pattern

A total for every day of a span, when some days have no rows at all: make the full list of days first, then attach the totals to it with a join that keeps every day.

## Key insight

The tickets can only name days that had a sale. So the rows of the answer cannot come from the tickets. They come from a list of days made from the first sale to the last, one day at a time. Each day then takes its total, or 0 when it has none.

## Questions that lead there

1. Look at the five tickets. Which days between the first and the last sale have no arrow? Should they be in the answer? (picture: span)
2. Group the tickets by day and add them up. How many rows come back, and which days are missing? Why does 2 May get no group? (picture: lost-days)
3. The tickets give you the first and the last day. How could you get 2 May from 1 May, and then 3 May from 2 May? (picture: list-days)
4. What should tell the list to stop? Does your test look at the day already in the list, or at the day about to be added? (picture: last-day)
5. You have a list of days and a table of totals. What does a plain join do with a day that has no total? What do you want it to do? (picture: attach)
6. What does a quiet day show straight after that join? What should it show, and how do you change it? (picture: zero)
7. Suppose the table is empty. What is the earliest day then, and does your list still have a row? (picture: no-tickets)
8. Three tickets cost the same on one day. How much did that day bring in? (picture: same-price)

## Traps

- **Reading only the tickets.** The query groups the tickets and stops, so quiet days vanish. Ask: "Which day is missing, and does any ticket name it?" Let them run `quiet-gap-days`.
- **Stopping one day early.** The list ends before the day of the latest sale. Ask: "Which day does your list end on, and which day is the latest sale?" Let them run `last-day-inclusive`.
- **Going one day too far.** The test also passes on the latest day, so it adds one more. Ask: "What does your list do when it reaches the latest day?" Let them run `last-day-inclusive`.
- **NULL where 0 belongs.** The join keeps the quiet day, but its total has no value. Ask: "What should a day with no tickets show?" Let them run `quiet-gap-days`.
- **A row for an empty table.** With no tickets the earliest day is NULL, and the list starts with it. Ask: "How many rows should no tickets give?" Let them run `empty-table`.
- **Adding equal prices once.** A sum over distinct prices counts equal tickets as one. Ask: "What do the three tickets of 10 June add up to?" Let them run `same-price-sales`.

## Prerequisites

- Grouping rows and adding up a column.
- Joining two tables, and what happens to a row with no match.
- NULL means there is no value, which is not the same as 0.
- Dates stored as text in the form YYYY-MM-DD, and adding a day to one.
