## Pattern

Keep the top few of each group, where ties mean a group can return more rows than the number asked for.

## Key insight

Count amounts, not people. A window function gives each librarian a level among the different pay amounts of their own branch. Equal pay shares a level, and no level is skipped after it. Then one filter keeps levels one to three.

## Questions that lead there

1. Look at the librarians table (picture: tables). Riverside has four librarians. Are they on four different pay amounts?
2. We want a number for each librarian that depends on the others in the same branch. What splits the rows into one list per branch, and what puts the highest pay first in each? (picture: partitions)
3. Take Northside, where two librarians share the top pay. If every row gets its own number, which number does the third amount get? (picture: count-people)
4. Now equal pay shares a place. After two people share first place, which place does the next amount take? (picture: gap-after-tie)
5. What would the numbering have to do so the next amount takes the next place? (picture: one-per-amount)
6. Why can the filter on the level not sit beside the window function in one SELECT? Where does it go instead? (picture: levels)
7. Hilltop has three librarians and only two levels. Who is left out, and why? (picture: levels)
8. If you start from the branches, what does a branch with no librarians give? (picture: blank-row)

## Traps

- **Numbering people.** The candidate gives each librarian their own number in pay order. Ask: "If Ola and Ivo share the top amount, how many numbers does that use up?" Let them run `tied-top-pay`.
- **Ranking with gaps.** The candidate uses a rank that skips numbers after a tie. Ask: "After two people share second place, which place does the next amount take?" Let them run `tied-second-pay`.
- **Joining from the branches.** The candidate starts from the branches, so a branch with no librarians still gives a blank row that takes first place. Ask: "What does a branch with no librarians look like after the join?" Let them run `empty-branch`.
- **Merging equal rows.** A DISTINCT, or a group on name and pay, folds two librarians with the same name and pay into one. Ask: "Eastgate has two librarians called Sam Lee. How many rows does your query give for them?" Let them run `tied-third-pay`.

## Prerequisites

- Joining two tables on a shared key.
- Ordering by more than one column.
- Grouping rows, and why a group collapses them to one row.
- What a window function is, at least in outline.
