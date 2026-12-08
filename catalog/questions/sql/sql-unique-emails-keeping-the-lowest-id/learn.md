## Pattern

Keeping one row from each group of copies, and deciding which copy survives.

## Key insight

Copies of an email form a group. Inside each group one row wins, the one with the smallest roster_id. Pick that winner by comparing ids inside the group, then keep only the winners. The order the rows were typed in plays no part.

## Questions that lead there

1. In the example, how many rows carry milo@choir.example? Which of them should stay?
2. Why should row 4 go and row 2 stay? What single rule chooses between them?
3. Hana has two rows, but with two different emails. Should either one disappear? What makes two rows copies of each other?
4. Suppose a sixth row had Ruth's email and an id bigger than 5. Could it ever survive?
5. For one email, how would you find its smallest roster_id using only the rows that carry that email?
6. Once you know the winners, how would you return the whole rows that match them?
7. Ruth's email appears only once, so it has no copy to beat. What should happen to her row?

## Traps

- **Keeping the first row typed.** They take whichever copy comes first in the table. Ask: "Does the typed order decide the survivor, or the id?" Let them run `ids-out-of-order`.
- **Dropping every repeated email.** They keep only emails that appear once. Ask: "Should Milo's first sign-up vanish just because the email came again?" Let them run `three-copies`.
- **Treating one name as one singer.** They group by singer_name. Ask: "Are the two Sams on rows 1 and 2 the same singer?" Let them run `same-name-two-emails`.
- **Losing rows without a copy.** They filter out anything that has no duplicate. Ask: "What does your query return for a table with no repeats at all?" Let them run `all-unique`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Grouping rows by one column and reading each group.
- Comparing two rows of the same table.
- Knowing that a number column can decide between copies.
