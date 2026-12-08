## Pattern

Matching each row to the rows that point at it, then keeping the groups that reach a set size.

## Key insight

A baker's direct reports are the rows whose reports_to is that baker. Look one level down only. A report's own reports belong to someone else's count.

## Questions that lead there

1. In the example, how many bakers name Mara as their lead? Which rows are they?
2. Does Tomas count toward Mara? Why or why not?
3. Lidia has four reports. Are they direct reports of Mara, and do they add to her total?
4. Ola has three direct reports, and each of them has two more. How many people sit under Ola, and how many name her directly?
5. A baker has exactly five direct reports. Should that baker be in the result? What does a test for exactly five do to a baker with six?
6. What does your query return for an empty table, and why?
7. Once you can count the direct reports of each baker, how would you keep only those with at least five?

## Traps

- **Counting reports of reports.** They follow the chain down and count everyone under a baker. Ask: "Ola has nine people under her. How many of them name her directly?" Let them run `indirect-chain`.
- **Testing for exactly five.** They keep only managers whose count is five. Ask: "What does your query do with a baker who has six?" Let them run `six-reports`.
- **Testing for four.** They keep managers with four or more. Ask: "Does Ines meet the rule in the statement?" Let them run `four-and-five`.
- **Forgetting the empty table.** They assume at least one row comes back. Ask: "What is in the result when no bakers exist?" Let them run `empty-table`.

## Prerequisites

- Joining a table to itself with ON.
- Counting matching rows for each key.
- Filtering on a count after it is worked out.
- Reading NULL as no lead.
