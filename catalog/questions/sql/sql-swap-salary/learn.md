## Pattern

Giving one column a new value in every row, when each row can be decided on its own: one expression with a branch for each known value and one branch for all the rest.

## Key insight

Each row's new shift depends only on the shift stored in that row. So decide every row once, from its stored value: early gives late, late gives early, and anything else gives itself. Two steps fail because after the first one a new late looks just like an old one.

## Questions that lead there

1. Four members hold early, Off, nothing and late. What shift should each of them come back with? (picture: meet)
2. Suppose we first turn every early into late. Which two members now look the same? (picture: two-steps)
3. Now we turn every late into early. Where does Fay end up, and where should Fay be? (picture: two-steps)
4. What must each row's decision be made from, so that Fay's new value is never changed again? (picture: two-tests)
5. How would you write one test for each word, and what happens to the second test once the first is true? (picture: two-tests)
6. Gil holds Off. Which of your two tests is true for Gil, and what does the expression give then? (picture: keep-rest)
7. How do you give back the stored value for every row that passes neither test? Does Hal's NULL need a test of its own? (picture: keep-rest)
8. In a rota where everyone holds early, could you find the word late by looking in the table? (picture: one-word)
9. Read the final rows aloud. Does every member appear exactly once, and what fixes their order? (picture: answer)

## Traps

- **Two steps over the column.** Early becomes late in one step, then late becomes early in the next, which flips the first rows back. Ask: "After your first step, Eli holds late. What does the second step do to Eli's row?" Let them run `one-shift-only`.
- **Dropping the other values.** There are two branches and no ELSE, so Off turns into NULL. Ask: "What does your expression give for a row that holds Off?" Let them run `stray-value`.
- **Looking up the other word.** The query takes the other shift from the table, which fails when only one shift is there. Ask: "If everyone holds the same shift, what does your lookup return as the other one?" Let them run `one-shift-only`.
- **Losing the missing shifts.** An answer that stacks filtered copies picks the last copy with NOT IN alone, so members with no shift disappear. Ask: "Is your last test true when the shift is NULL?" Let them run `null-only`.

## Prerequisites

- Selecting columns from one table and giving a column a name.
- Writing a CASE expression, and knowing that it takes the first true branch.
- NULL: comparing it with a word is never true, and IS NULL finds it.
- Ordering a result with ORDER BY.
