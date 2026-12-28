## Pattern

Count into rows found by a key, then sort the row and column names for the output.

## Key insight

Each order changes exactly one count. Its table number picks the row and its food picks the column, so one pass fills every row once the columns are known.

## Questions that lead there

1. Show `question`. Which parts of an order decide where it lands on the right? Which part never matters?
2. Table 2 has two zeros in its row. Where do they come from, if nobody ordered those foods?
3. How would you fill one entry with no cleverness at all? How many times would you read the orders for the whole display table?
4. How many entries does a single order change? So what could you do instead?
5. You read the first order, Tea at table 10. Can you write that row now? What don't you know yet?
6. Show `columns`, then step through it. Why does the header row stay empty until the end? What would have gone wrong with Naan?
7. An order arrives for table 9. How do you get to that table's counts without looking through the others?
8. Show `fill`, then step through it. Stop at the third step. This order was here before, so does it count?
9. Look at the finished counts. What is still wrong with the order of the rows? Show `number-order`, then step through it.
10. The table numbers arrive as text. What happens if you sort them that way? Ask for a guess, then show `text-order` and step through it.

## Traps

- **Sorting the table numbers as text.** Ask: "Which comes first as text, 10 or 2?" Let them run `numeric-table-order`.
- **Leaving the foods in the order they first appear.** Ask: "Which food did your code meet first?" Let them run `example-1`.
- **Dropping repeated orders.** A set of orders loses some of the counts. Ask: "Is the same order twice one plate or two?" Let them run `same-order-repeated`.
- **Sorting the foods without regard to capital letters.** Ask: "Which has the smaller character code, a capital B or a small a?" Let them run `small-letter-goes-last`.

## Prerequisites

- Reading and updating a dictionary or map by key.
- Collecting the different values of a list in a set.
- Sorting text and sorting numbers.
