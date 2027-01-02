## Pattern

Dynamic programming over columns: for each column, keep the best total with no coin in it and the best total with one.

## Key insight

A column gives at most one coin, and its larger coin shuts the same cells as its smaller one. So each column is left empty or gives its larger coin. A new column only needs to know whether the column just before it is empty.

## Questions that lead there

1. Show `question`. Which cells does the tinted coin rule out?
2. In the first example, what happens if you take the 6 first?
3. How many coins can one column give?
4. Show `same-cells`. Pick the top coin of column 1, then the bottom one. What changes about the cells they shut?
5. So when would you ever take the smaller coin of a column?
6. Now there are two choices for the last column. What is left to solve after each one? Show `choices`, then step through it.
7. Which boxes in that picture ask the same question? What does that do to the work at 100,000 columns?
8. Go left to right instead. If you take this column's coin, what must be true of the column before it?
9. And if you leave this column empty, which earlier totals could you carry over?
10. So which two numbers do you keep? Show `walk`, then step through it.
11. After the last column, which of the two do you return?

## Traps

- **Treating the rows as separate lines.** Ask whether a top coin touches the bottom coin of the next column. Let them run `diagonal-trap`.
- **Taking the largest coin first.** Ask what the 6 costs them. Let them run `example-1`.
- **Taking every other column.** Ask whether two columns in a row may stay empty. Let them run `example-4`.
- **Overwriting the empty total before the taken total reads it.** Ask which pair the new totals should come from. Let them run `bottom-wins`.
- **Returning only the taken total.** Ask whether the last column must give a coin. Let them run `falling`.

## Prerequisites

- Arrays and a single pass over them.
- Reading a two-row grid by row and column.
- Recursion, enough to follow a tree of calls.
