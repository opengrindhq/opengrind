## Pattern

Listing rows of one table by a value in another, when the other table may have no row for them. The running example is a choir with five members. Anya has a stipend of 650, Bilal has exactly 1000 and Cora has 1400. Davi has a stipend row whose amount is not set yet, and Elsa has no stipend row.

## Key insight

After every member is kept, Davi and Elsa both show NULL as the amount. They are different cases. Elsa has no row, so even the stipend's own `member_id` is NULL. Davi's row exists, so its `member_id` is filled in. Test that column to bring back Elsa and not Davi.

## Questions that lead there

1. Look at the two tables (picture: two-tables). Which members should come back? Why Elsa and not Davi?
2. Suppose we keep only the members who match a stipend row (picture: plain-join). Who is missing, and could a later filter bring Elsa back?
3. Now keep every member (picture: every-member). What do the two stipend columns hold for Davi, and what for Elsa?
4. Test whether each amount is under 1000 (picture: amount-test). What does the test give when the amount is NULL? Who is kept? What would change for Bilal if the test were "at most 1000"?
5. We need a second test that is true for Elsa (picture: which-null). Which column should it ask about, so that Davi stays out?
6. Put the two tests together (picture: whole-test). Should a member pass both, or either one? Go through Davi's row: what does "false or NULL" give, and is Davi kept?
7. Could you write one query for each kind of member and stack the results (picture: two-groups)? What happens to two members with the same name (picture: same-names)?

## Traps

- **Dropping members with no row.** They match the tables and keep only the pairs. Ask: "Elsa has no stipend row. Is Elsa in your joined rows?" Let them run `no-stipend-row`.
- **Losing them again in the filter.** They keep every member in the join, then test only the amount. Ask: "What does the amount test give for a member with no stipend row?" Let them run `one-of-each`.
- **Counting exactly 1000.** They write "at most 1000". Ask: "Is a stipend of exactly 1000 under 1000?" Let them run `exactly-1000`.
- **Keeping an amount that is not set.** They keep every row where the amount is NULL. Ask: "Does this member have a stipend row? Do we know that its amount is under 1000?" Let them run `null-amount`.
- **Merging members who share a name.** They combine two groups in a way that removes equal rows. Ask: "Two members have the same name and the same amount. How many rows should there be?" Let them run `same-names`.

## Prerequisites

- Matching rows of two tables on a shared column.
- Knowing that a comparison with NULL gives NULL, and that `WHERE` keeps a row only when its test is true.
- Knowing that a missing value is not the same as zero.
