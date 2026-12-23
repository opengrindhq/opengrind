## Pattern

A running total: a sum that grows row by row down a list, kept separately for each group.

## Key insight

Each row needs its own set of rows to add: the same guest's evenings, from the first up to and including this one. A window function adds up related rows and keeps every row. Its three parts are the three limits: the split picks the guest, the order picks what counts as earlier, and the frame says where to stop.

## Questions that lead there

1. Look at Ana's evenings (picture: evenings). Which of the rows count for Ana on 4 March, and why not the others?
2. If you group by guest and add the games, how many rows come back? How many do we need? (picture: keep-rows)
3. Now the sum sits beside every evening, split by guest. What is wrong with Ana's total on 2 March? (picture: keep-rows)
4. What has to be true of Ana's rows before "stop at this one" means anything? Then which rows does the sum add on 4 March? (picture: so-far)
5. The table has a night_id. What would Ana's total on 2 March be if you ordered by it, and which evening is wrongly in there? (picture: stored-order)
6. Say you order by date but forget the split by guest. Whose games are in Ana's total on 4 March? (picture: mixed)
7. If the sum stops at the row before, what does Cal get, who came only once? (picture: own-evening)
8. You already have an order inside the window. Why does the query need another one at the end? (picture: answer)

## Traps

- **One row for each guest.** The candidate groups by guest, so the evenings are folded away. Ask: "How many evenings did Kai have, and how many rows does your query give for Kai?" Let them run `long-run`.
- **Mixing the guests together.** The candidate adds every evening up to the date, with no split by guest. Ask: "Whose games are in Ben's total on 1 May?" Let them run `interleaved-guests`.
- **Ordering by the row number.** The candidate orders by night_id, the order the rows were stored. Ask: "Eve's first stored row is for 3 July. Which evenings should its total hold?" Let them run `out-of-order-insert`.
- **Leaving out the evening itself.** The candidate adds only the evenings before the row. Ask: "Dee came once. What is Dee's total that evening?" Let them run `single-visit`.

## Prerequisites

- Adding up a column with SUM and GROUP BY.
- Sorting by more than one column.
- What a window function is, at least in outline.
