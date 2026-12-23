## Pattern

Keep the rows of one period, add them up for each product, then keep the products whose total reaches a limit.

## Key insight

The two tests are about different things. The date is about one sale, so it is tested before anything is added. The limit is about a product's total, so it is tested after. The period ends just before the next month starts, which takes in every time of day on the last day.

## Questions that lead there

1. Pick one product. Which of its sales are in February, and what do they add up to? (picture: shop)
2. After the join, why does Dill Tray have no row, and does that matter here? Which rows must go before we add anything? (picture: month)
3. Put these in text order: 2020-02-29, 2020-02-29 15:00:00, 2020-03-01. Where can the month end so that the sale at 15:00 is kept? (picture: last-day)
4. How do we get one total for each product? What would Beech Tub's total be if every month were still there? (picture: totals)
5. Suppose we ask each single sale to reach the limit. What happens to Aster Pot, and to Cedar Box's total? (picture: limit-on-sales)
6. When can a total be tested, and why not earlier? Aster Pot has exactly the limit: which comparison keeps it? (picture: test-total)
7. Suppose the totals were already in a table of their own. How would you test the limit then? (picture: named-totals)

## Traps

- **Limit on single sales.** They keep only sales that reach the limit, then add. Ask: "Clover Pot has three February sales, each under the limit. What do they add up to?" Run `combined-small-orders`.
- **Last day cut short.** They end the month at the text 2020-02-29. Ask: "A sale is at 15:00 on the last day. Does its text come before or after 2020-02-29?" Run `boundary-day`.
- **Other months counted.** They add up every sale of a product. Ask: "Ash Tray sold most of its units in January. Should they be in the February total?" Run `other-months-excluded`.
- **Strict limit.** They ask for more than the limit. Ask: "Sorrel Bed reaches exactly the limit. Should it be listed?" Run `combined-small-orders`.

## Prerequisites

- Joining two tables on a shared id.
- Keeping rows with a test on a column.
- Grouping rows, and adding up a column in each group.
- Comparing two pieces of text by their order.
