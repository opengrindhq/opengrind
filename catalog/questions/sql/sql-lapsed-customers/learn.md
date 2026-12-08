## Pattern

Finding the members of one group who have no match in a later group, such as customers who stopped coming back.

## Key insight

Think in whole customers, not sales. Take the customers who bought in the first half, then drop every customer who also bought in the second half. Each customer should come out once, however many sales they made.

## Questions that lead there

1. In the example table, which customers bought at least once between 1 January and 30 June?
2. Ann bought in that window. Did she also buy between 1 July and 31 December?
3. Should Ann be in the answer? Why or why not?
4. Cal has a sale in the second half and none in the first. Is Cal in your first list at all?
5. Dee made one sale in the first half. How many rows should Dee contribute to the answer?
6. If you join the sales table to itself on the buyer, how many rows does Ann produce, and how many of them are useful?
7. Which words in SQL take one list of values away from another list?

## Traps

- **Keeping customers who bought in both halves.** They filter to the first half and stop there. Ask: "Is Ann still in your result, and should she be?" Run `both-halves`.
- **Returning customers who only bought later.** They swap the two halves by mistake. Ask: "Which half does a customer who only bought in August belong to?" Run `only-second-half`.
- **Repeating customers who bought often.** Each first-half sale gives a row. Ask: "How many rows does a customer with three sales in the first half give?" Run `many-in-first`.
- **Misreading the edge days.** A sale on 30 June and one on 1 July sit on either side of the split. Ask: "Which half does a sale on 30 June fall in, and which does one on 1 July fall in?" Run `boundary-dates`.

## Prerequisites

- Filtering rows by a date range.
- Working with a list of names, one name per row.
- Comparing two lists to find what they share, or what one has that the other lacks.
- Reading a table where one customer appears on several rows.
