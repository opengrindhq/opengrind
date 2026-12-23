## Pattern

Matching each row of a table to the other rows that name it, then keeping the ones that are named often enough: a self join, a count for each lead, and a test on the count.

## Key insight

A baker's own row doesn't say who reports to them. The rows that name the baker in reports_to do. So match the table to itself once, which goes down exactly one level, and count the matched rows for each baker's id.

## Questions that lead there

1. Look at the table, not the chart. How do you find out who reports to Mara, and which column do you look in? (picture: chart)
2. We need Mara's id from one row and reports_to from other rows. How can one query read the same table for both? (picture: match)
3. Mara's own row has NULL in reports_to. Which baker does it match? (picture: match)
4. After the join there are several rows for Mara. How do you get one row that says how many? (picture: count)
5. Rhys has no row after the join. Could that make the answer wrong? (picture: count)
6. You only have the count once the rows are grouped. Where can the test on it go? (picture: count)
7. Nico has six direct reports and Ines has four. Who should be returned, and what must the test say? (picture: threshold)
8. Ola has nine bakers below, on two levels. How many of them name Ola directly? (picture: one-level)
9. Two different bakers are called Sam. What do you group by so that they stay apart? (picture: same-name)
10. How could you get each baker's count without a join? What count would Rhys have then? (picture: per-baker)

## Traps

- **Testing for exactly five.** The query keeps only a count of exactly five, so a baker with more is lost. Ask: "What does your query do with a baker who has six?" Let them run `six-reports`.
- **Letting four through.** The limit is one too low. Ask: "Does Ines, with four direct reports, meet the rule in the statement?" Let them run `four-and-five`.
- **Counting reports of reports.** The query follows the lines all the way down and counts everyone below a baker. Ask: "How many bakers name Ola directly?" Let them run `indirect-chain`.
- **Grouping by the name alone.** Two bakers with one name are counted as one. Ask: "What tells two bakers called Sam apart?" Let them run `shared-name`.

## Prerequisites

- Joining two tables on a matching id.
- Grouping rows and counting within each group.
- NULL: a comparison with it is never true.
