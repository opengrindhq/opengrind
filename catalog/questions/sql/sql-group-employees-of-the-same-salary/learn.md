## Pattern

Keep only the groups with more than one row, then number those groups with no gaps, while still listing every row in them.

## Key insight

A band number belongs to a shared pay, so the pays held by one worker must be gone before anything is numbered. Count the workers on each pay without losing their rows, drop the workers whose count is one, and only then number the different pays that are left.

## Questions that lead there

1. Look at the workers table. Which pays are shared, and which band should each one get? (picture: workers)
2. Can you tell from Ada's row alone that nobody else is on that pay? What would you have to count? (picture: holders)
3. We want that count next to each worker, with every name still there. What keeps the rows while it counts each group? (picture: holders)
4. Which counts mean that a pay is shared? Who goes? (picture: holders)
5. The workers on shared pays are left. If each row gets its own number, what do Bea and Cal get? (picture: three-ways)
6. Now equal pays share a number, but the next pay's number counts the rows before it. What does Eli get? (picture: three-ways)
7. What should the numbering count, so that Eli's pay is the second band? (picture: three-ways)
8. Suppose you number every worker first and drop Ada and Dee after. Which numbers are left? (picture: too-early)
9. Two workers share a band. What decides who comes first? (picture: inside-a-band)
10. What if you made one row for each pay first? How would you get the names back? (picture: join-back)

## Traps

- **Keeping workers paid alone.** Every worker is numbered and nobody is dropped. Ask: "Who else is on Ada's pay?" Let them run `singleton-between`.
- **Numbering before dropping.** The workers paid alone take numbers, and the numbers leave with them. Ask: "When Ada is dropped, what happens to the number Ada had?" Let them run `gap-in-bands`.
- **A gap after a tie.** The right workers are kept, but the numbering counts rows, so the second band's number is too high. Ask: "How many different pays are lower than Eli's?" Let them run `gap-in-bands`.
- **Sorting a band by name.** It looks right whenever names and worker numbers run the same way. Ask: "Which of Xia and Wes has the lower worker number?" Let them run `name-order-differs`.
- **Expecting a row when no pay is shared.** The right result is empty, and that is not an error. Ask: "If every pay is different, who should come back?" Let them run `all-unique`.

## Prerequisites

- Counting rows for each value with `GROUP BY` and `COUNT`.
- What a window function is: a value for each row, computed from a group of rows.
- Naming a step with `WITH` and reading from it in the next one.
- Sorting by two columns with `ORDER BY`.
- For the second approach: `HAVING`, and joining two tables on a column.
