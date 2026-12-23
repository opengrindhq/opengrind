## Pattern

Finding the whole numbers that are absent from a table. The table holds only the numbers that are present, so the query makes the full list first and then removes the ones that have a row.

## Key insight

A missing number has no row, so no filter on the table can return it. Make every number from 1 to the highest ticket, then keep the ones that no ticket carries. The list starts at 1, not at the lowest ticket, and it starts only if there is a ticket at all.

## Questions that lead there

1. Look at the three tickets. Which numbers do we have to check, and what decides the last one? (picture: the-table)
2. Suppose you add one to each ticket number and look for the result. Which missing numbers does that find, and which does it lose? (picture: next-door)
3. The table can't show you 5. Where could a 5 come from? If you have one number, how do you make the next, and when do you stop? (picture: counting)
4. Now you have every number from 1 to the highest ticket. How do you decide which ones to keep? (picture: keep-missing)
5. Suppose the list starts at the lowest ticket. Which number is never checked? (picture: where-to-start)
6. The table is empty. What is the highest ticket, and what is already in your list? (picture: no-tickets)

## Traps

- **Looking only one past each ticket.** It gives one number for each gap, and nothing below the first ticket. Ask: "How many numbers are missing between tickets 2 and 40, and how many do you return?" Let them run `long-gap`, or `starts-late-short-gap`, where 1 and 5 are lost.
- **Starting the list at the lowest ticket.** Any number below it is never checked. Ask: "What is the first number in your list, and what does the task count from?" Let them run `id-one-missing`, or `starts-late-short-gap`, where 1 is lost.
- **Starting the list even when there are no tickets.** The list holds 1 before any ticket is read, so an empty table returns 1. Ask: "What is in your list if the table has no rows?" Let them run `empty-table`.

## Prerequisites

- Reading the largest value of a column with MAX.
- Keeping rows whose value is not in another list, with NOT IN or NOT EXISTS.
- Naming a query with WITH and reading from it.
- What a comparison with NULL gives.
