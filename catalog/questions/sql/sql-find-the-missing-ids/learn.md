## Pattern

Finding the values that are absent from a run of whole numbers, where the table only holds the ones that are present.

## Key insight

The table lists only the numbers that exist. To find the missing ones, you must first make the full run of numbers, then drop the ones that have a row. A number inside a gap exists only in your list, never in the table.

## Questions that lead there

1. Look at the example table. Which numbers from 1 to 8 are not in it?
2. Where does your list of numbers start? Should it start at the lowest ticket, or somewhere else?
3. Between tickets 2 and 4 there is one missing number. Between tickets 2 and 40 there are many. How would you get every one of them?
4. If the table had no rows at all, what would the highest ticket be? What should come back then?
5. Which list do you need before the table can tell you anything: the numbers you want, or the tickets you have?
6. Once you have that list, how would you keep only the numbers that have no ticket?

## Traps

- **Starting at the lowest ticket.** The list begins where the table begins, so the number 1 is never checked. Ask: "What is the smallest ticket in your table, and where should the list begin?" Run `id-one-missing`.
- **Listing one number per gap.** The query returns only the number just after each ticket. Ask: "After ticket 2 there is a gap up to 40. How many of those numbers should come back?" Run `long-gap`.
- **Returning a number for an empty table.** The list gets a starting number even when there are no tickets. Ask: "What should come back when there are no tickets at all?" Run `empty-table`.

## Prerequisites

- Filtering rows with NOT IN or a similar test.
- Making a list of numbers from a start value and a stop value.
- Reading the largest value in a column.
- Ordering results in ascending order.
