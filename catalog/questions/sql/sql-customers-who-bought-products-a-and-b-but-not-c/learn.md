## Pattern

Keeping the groups that have some of several items, and leaving out those that have a forbidden one.

## Key insight

Judge each customer on all of their rows together. One row only tells you about itself, so each of the three checks has to look at the whole history of the customer.

## Questions that lead there

1. Take customer 1 in the example. Which of their rows answer the sourdough question, and which answer the brioche question?
2. Do customer 1's sourdough and brioche have to be on the same receipt?
3. Customer 3 bought brioche and sourdough. Why is that customer still left out of the answer?
4. Customer 2 has sourdough only. Which of the three checks does that customer fail?
5. If customer 1 had bought brioche twice, how many rows would a join give that customer, and how many should the answer show?
6. Which of the three checks asks for none of an item, and how does that differ from the other two?
7. Once each customer has a yes or no, how many rows should customer 1 contribute to the answer?

## Traps

- **Bought the third item as well.** They test only sourdough and brioche and forget the croissant. Ask: what does your query say about customer 3, who also bought croissant? Run `bought-c-as-well`.
- **Accepting one item in place of both.** They keep a customer who bought sourdough or brioche. Ask: does customer 2 meet the rule as the statement words it? Run `only-one-item`.
- **Repeat purchases.** They join the rows and get one line for each pair. Ask: how many rows does a customer who buys brioche twice give in your result? Run `repeated-purchases`.

## Prerequisites

- Filtering rows with WHERE and a comparison on text.
- Grouping rows so that each customer is one line, and counting rows in a group.
- The idea of a check that asks about a related set of rows for each row.
- Telling apart a customer who has no rows from one whose rows fail a test.
