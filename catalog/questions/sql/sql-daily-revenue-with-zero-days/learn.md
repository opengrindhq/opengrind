## Pattern

Building a complete list of days first, then attaching the totals to it, so that days with no sales still appear.

## Key insight

A query that only reads the sales cannot show a day with no sales. The list of days has to come from somewhere else. Each day then takes its total, with 0 when there is none.

## Questions that lead there

1. In the example, which days from 1 May to 6 May appear in your result? Which days are missing?
2. Why would 2 May be missing from a query that only reads the ferry_tickets table?
3. Where could a row for 2 May come from, if the table has no ticket on that day?
4. Is 6 May, the latest sale, still in your list of days? Does your list stop one day early?
5. Once you have one row for each day, how do you attach that day's total to it?
6. What should the total show when a day has no matching sales, and how do you make it show that?
7. On 1 May there are two tickets. How many rows should that day give in the answer?

## Traps

- **Reading only the sales days.** They group the tickets and stop, so quiet days vanish. Ask: 'Which day is missing from your result, and does the table hold a ticket for it?' Run `quiet-gap-days`.
- **Dropping the last day.** They stop the list one day before the latest sale. Ask: 'Is 2 July in your result when the latest sale is on 2 July?' Run `last-day-inclusive`.
- **Adding equal prices once.** They use a sum over distinct prices, so equal tickets count as one. Ask: 'What do the three 6.00 tickets of 10 June add up to?' Run `same-price-sales`.

## Prerequisites

- Grouping rows and summing a column.
- Working with dates stored as text in the form YYYY-MM-DD.
- Recognising that a missing match gives an empty value, not a zero.
- Reading a query that builds a list of rows step by step.
