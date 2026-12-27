## Pattern

Sort the cells by value, and use union-find on rows and columns to rank equal cells together.

## Key insight

From the smallest value up, a cell only has to beat the largest rank already given in its row and its column. Equal cells can be linked through rows and columns, and a linked group takes one rank: one more than the largest rank in any of its lines.

## Questions that lead there

1. Show `question`. Which cells can you rank at once, and why?
2. The 3 in the bottom row sits under a 2. What is the smallest rank it can have?
3. In what order would you visit the cells so that you never have to change a rank?
4. When you reach a cell, which ranks in its row and column do you really need? Show `one-by-one`, then step through it.
5. In that picture, both 30s share a column. What went wrong, and when?
6. So what must you know before you rank the top 30?
7. Go back to the grid in `question`. Which 5s must match? Do the top-left one and the bottom one share a line? Show the first stage of `links`.
8. What does one cell tell you about its row and its column? Show the lines, then the groups.
9. One group covers several rows and columns. Which rank must it beat? Show `by-value`, then step through it.
10. The 5s joined row 1 to column 1. Should that still hold when you reach the 8s?

## Traps

- **Ranking equal cells one after the other.** Ask what the second one sees in its row. Let them run `late-tie`: the two 30s get 2 and 3.
- **Giving every copy of a value the same rank.** Ask whether two equal cells with no shared line have a rule between them. Let them run `example-1`.
- **Keeping the joins from the last value.** Ask what the groups of the 1s have to do with the 3s. Let them run `example-1`: the lower 3 gets 3, not 2.
- **Matching only cells that share a line directly.** A tie can pass through a third cell. Let them run `linked-ties`: the top-left 5 gets 2, not 3.
- **Reading only the row's largest rank.** Ask what the column says. Let them run `negative-values`.
- **Using the same number for row 0 and column 0.** Joins then mix rows with columns. Let them run `linked-ties`.

## Prerequisites

- Sorting cells by value while keeping their positions.
- Union-find: a root for each group, and joining two groups.
- Seeing a grid as a graph whose nodes are its rows and columns.
