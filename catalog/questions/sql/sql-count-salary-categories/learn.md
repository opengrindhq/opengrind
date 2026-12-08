## Pattern

Counting rows into a fixed set of groups, where some groups may end up empty and must still appear.

## Key insight

A count is only made for groups that have rows. A band with no members has no rows at all, so it vanishes unless you name the band yourself and count into it.

## Questions that lead there

1. Count the members in each band on the example table by hand. How many bands did your result show?
2. Which band in the example has the fewest members? Would it still show if it had none?
3. Take a member with an income of exactly 30000. Which band does the rule give them, and does your query agree?
4. A member has no declared income. Which band does the rule put them in?
5. Suppose the table is empty. What does your result contain, and what should it contain?
6. Where does the list of three bands come from in your query, the table or your own writing?
7. If a band has no members, what should its count be?

## Traps

- **Dropping empty bands.** They count the members in each band and nothing more. Ask: 'What comes back for a band with no members?' Let them run `no-high-members`.
- **Exclusive ends.** They write greater-than and less-than and leave out the boundary. Ask: 'Which band gets an income of exactly 30000, and which gets exactly 60000?' Let them run `boundary-incomes`.
- **Counting undeclared incomes as low.** They treat a missing income as below the lowest line. Ask: 'Is a missing income below 30000?' Let them run `all-undeclared`.
- **Forgetting the empty table.** They return nothing when there are no rows at all. Ask: 'Should the bands appear when there are no members?' Let them run `empty-table`.

## Prerequisites

- Grouping rows and counting them.
- Writing range tests with less-than, greater-than and BETWEEN.
- Knowing that a comparison with NULL is neither yes nor no.
- Reading a table where one column can be empty.
