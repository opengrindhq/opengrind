## Pattern

Listing every row of one table, with values from a second table where a match may be missing.

## Key insight

A member with no stipend row still belongs in the result. A missing match is not an error. It shows up as empty values on the other side, so you decide on purpose which of those rows stay. An empty amount is a different case. It is not known to be under 1000, so it does not qualify.

## Questions that lead there

1. Run your query on the example. Which members should be in the result, and which are missing?
2. Ben has a stipend of 1500. Why is he left out, and is that the right outcome?
3. Dev has no row in the stipends table. What does your query make of him?
4. If a member has no row at all, which of your conditions can still be true for them?
5. Suppose a member has a row, but the amount in it has not been set. Does that member belong in the result?
6. Chloe has 800 and Aoife has 450. Is there any stipend value that sits on the line between in and out? What would you do with it?
7. Write the result down by hand from the example. Does your query give the same set of members?

## Traps

- **Dropping members with no row.** A plain match loses them. Ask: "Dev has no stipend row. What does matching him to one give?" Let them run `no-stipend-row`.
- **Counting exactly 1000.** They write "at most 1000". Ask: "Is a stipend of exactly 1000 under 1000?" Let them run `exactly-1000`.
- **Keeping an empty amount.** They keep any row with an empty amount, as if it were a missing member. Ask: "Has that amount been set, and is it known to be under 1000?" Let them run `null-amount`.

## Prerequisites

- Matching rows between two tables on a shared id.
- Comparing a number with a limit, and noticing the edge of the range.
- Knowing that a missing value is not the same as zero.
