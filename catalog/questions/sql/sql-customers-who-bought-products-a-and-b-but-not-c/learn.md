## Pattern

Keeping the customers who have a row of one kind and a row of another, and no row of a third. The running example is a bakery with four customers. Customer 21 bought sourdough, brioche and sourdough again. Customer 22 bought sourdough and a croissant, customer 23 bought all three items, and customer 24 bought only a brioche.

## Key insight

One row holds one item, so no single row can prove "both" or "never". Start from the sourdough rows. For each one, search the whole table for the same customer: a brioche must be there, and a croissant must not. Then list each customer once.

## Questions that lead there

1. Look at the nine rows. Which customers belong in the answer, and why is each of the others left out? (picture: meet)
2. Suppose we ask one row to be sourdough and brioche at once. How many rows pass, and why? (picture: one-row)
3. Keep only the sourdough rows. Who is already out, and what do we still need to know about the rest? (picture: one-row)
4. For one sourdough row of customer 21, where in the table could the brioche be? What must the two rows share? (picture: brioche)
5. Which sourdough row finds no brioche, and what happens to it? (picture: brioche)
6. Customer 23 is still here. If you test that the row itself is not a croissant, who is removed? (picture: croissant)
7. So where should we look for the croissant, and what must the search find for the customer to stay? (picture: croissant)
8. Two rows passed every test. How many customers is that, and how do you list each one once? (picture: once)
9. Another customer bought sourdough three times and brioche twice. How many rows does a join of the two give, and how many are left if you only check that a brioche is there? (picture: pairs)
10. Now bring each customer's rows together instead. What total do you need for each item, and what must each total be? (picture: totals)
11. Would it be enough to count two different items for each customer? Try customer 22. (picture: how-many)

## Traps

- **Both items on one row.** The query asks one row to be sourdough and brioche, so nothing comes back. Ask: "How many items does one row hold?" Let them run `ids-in-any-order`.
- **Forgetting the croissant.** The query checks the two required items and stops. Ask: "What does your query say about a customer who bought all three?" Let them run `bought-c-as-well`.
- **Testing the croissant on the wrong row.** The query asks that the sourdough row is not a croissant, which is always true. Ask: "Which row does your croissant test look at?" Let them run `bought-c-as-well`.
- **One item in place of both.** The query keeps a customer who bought sourdough or brioche. Ask: "Does a customer with only sourdough meet the rule?" Let them run `only-one-item`.
- **Counting different items.** The query keeps every customer with exactly two different items. Ask: "Which two items could they be?" Let them run `croissant-and-one-other`.
- **Repeat purchases.** The query joins the rows and lists a customer once for each pair. Ask: "How many rows does a customer with three sourdoughs and two brioches get?" Let them run `repeated-purchases`.

## Prerequisites

- Filtering rows with `WHERE`, one row at a time.
- A subquery: a query inside another query.
- Giving one table two names in a query, so that its rows can be compared with each other.
- Removing repeated rows with `DISTINCT`.
- Grouping rows and adding up a value in each group, for the second approach.
