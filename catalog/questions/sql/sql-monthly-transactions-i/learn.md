## Pattern

Counting and totalling rows in groups, where each group also counts the rows that pass one test.

## Key insight

Every group is built from all of its rows, including the ones that fail the test. The test only decides which rows add to the approved columns. The two easy mistakes are losing a group, and getting an empty sum where a zero belongs.

## Questions that lead there

1. In the example, take January with card country GB. How many attempts are there, and how many were approved?
2. Which rows belong to that group, and how did you decide which month each row falls in?
3. What would the total become if you first removed the declined attempts?
4. Where should the attempts with no known country appear, and does your query keep them?
5. Suppose a month had only declined attempts. What would your approved amount show for it, and what should it show?
6. Why does the time 23:59:59 on 31 January decide which month a payment is in?
7. How would your query tell January 2025 apart from January 2026?

## Traps

- **Dropping the unknown country.** They keep only the rows with a known country, so that group vanishes. Ask: "Where do the attempts with no card country go in your result?" Run `null-country`.
- **Empty approved sums.** They add up the approved amounts and show nothing for a month with no approved rows. Ask: "What does the approved column show for a month where every attempt was declined?" Run `only-declined-month`.
- **Ignoring the year.** They take the month number from the date. Ask: "Are January 2025 and January 2026 the same month?" Run `same-month-two-years`.
- **Losing the boundary.** They mishandle attempts on the last and first seconds of a month. Ask: "Which month does 23:59:59 on 31 March belong to, and which does 00:00:00 on 1 April belong to?" Run `month-boundary`.

## Prerequisites

- Grouping rows and counting them with COUNT.
- Adding up amounts with SUM, and knowing what SUM gives for no rows.
- Reading a timestamp stored as text and taking its month.
- Ordering results by more than one column.
