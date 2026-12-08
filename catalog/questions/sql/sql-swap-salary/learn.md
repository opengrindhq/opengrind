## Pattern

Mapping each row of one column to a new value, with every row decided on its own.

## Key insight

Each row's new shift depends only on its own old shift. Two labelled branches swap early and late, and one more branch keeps every other value as stored. That covers the whole table in one pass.

## Questions that lead there

1. In the example, what should Ada's shift be in the answer, and what does the table hold for her now?
2. Cy has no shift yet. Should Cy's row change, and what should it show?
3. Ada holds early. Does her new shift depend on any other row in the table?
4. Suppose you change Ada's row first, then look at Bo's row. Does Bo's answer depend on Ada's new value?
5. What should a row holding Off give back, and where in the statement does that rule come from?
6. Given that each row decides alone, how many different cases does one row's value fall into?
7. What does your rule give for a row whose shift matches neither label?

## Traps

- **Two passes over the column.** They swap early to late in one step, then run a second step that flips late back. Ask: After your first step, Ada holds late. What does the second step do to her row? Run `one-shift-only`.
- **Dropping the other values.** They write two branches and nothing else, so a stray value turns into NULL. Ask: What does your expression give for a row that holds Off? Run `stray-value`.
- **Losing the missing shifts.** In a split-and-stack answer they filter with NOT IN and leave out the NULL rows. Ask: Does a test for not early and not late hold when the value is NULL? Run `null-only`.
- **Looking up the other label.** They find the other shift from the table itself, which breaks when only one shift is present. Ask: If every member holds the same shift, what does your lookup return for the other label? Run `one-shift-only`.

## Prerequisites

- Writing a CASE expression with an ELSE branch.
- Telling NULL apart from a value with IS NULL.
- Ordering a result with ORDER BY.
- Why a second step over a column sees the output of the first step.
