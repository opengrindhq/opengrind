## Pattern

Grouping rows by a shared value, then keeping only the groups with more than one member and numbering those groups.

## Key insight

Count the workers per pay first and drop the pays held by one worker. Only then number what is left, from the lowest pay up, so the numbers have no gaps.

## Questions that lead there

1. Take pay 500 in the example. How many workers hold it, and should they be in the result?
2. Ada is paid 400 alone. Does she appear in the result, and what would she need to share for her to appear?
3. If you numbered every pay in the table from the lowest up, which number would pay 900 get in the example?
4. Could a pay held by one worker, sitting between two shared pays, change the numbers of the shared pays? Try it with a small table.
5. How could a count over each worker's pay tell you which workers to keep before any numbering?
6. Once only the shared pays remain, how would you give them numbers from the lowest with no gaps?
7. Once each worker has a band, how do you sort so that worker numbers order the rows inside a band?

## Traps

- **Single pays kept.** They keep every worker and number every pay. Ask: Does Ada, paid 400 alone, belong in the result? Run `singleton-between`.
- **Gaps in the numbers.** They number over all pays, so a single pay takes a number. Ask: In the gap table, what band does pay 200 get if pay 100 is counted? Run `gap-in-bands`.
- **Ordering by name.** They sort inside a band by worker name. Ask: In the name-order table, which of Xia and Wes should come first in band 1, and why? Run `name-order-differs`.
- **Nothing to report.** They invent a row when every pay is unique. Ask: If nobody shares a pay, what should the result show? Run `all-unique`.

## Prerequisites

- Counting rows per value with GROUP BY and COUNT.
- Window functions that number rows in order.
- Filtering rows with WHERE on a value computed in a WITH step.
- Sorting by two columns with ORDER BY.
