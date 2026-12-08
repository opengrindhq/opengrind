## Pattern

Keep the top few of each group, where ties mean a group can return more rows than the number asked for.

## Key insight

Count amounts, not people. Give each librarian their place among the different amounts in their own branch. People on the same amount share a place, and no place is skipped after them. Then keep the places one to three.

## Questions that lead there

1. Look at Riverside. How many different pay amounts does it have, and who sits on the lowest one?
2. Ben Ayala sits on the fourth amount at Riverside. Why does that amount go, when the third one stays?
3. Hilltop has three librarians but only two amounts. How many amounts is that, and why is nobody left out?
4. Suppose Mira and Tom both earned 42000, and Ken earned 40000. Who is out if you count people? Who is out if you count amounts?
5. Which of those two counts does the statement ask for, and why?
6. If every librarian had a place among their branch's amounts, what one filter would give the answer?

## Traps

- **Numbering people.** The candidate gives each librarian a number in pay order. Ask: "If Ola and Ivo share the top amount, how many numbers does that use up?" Let them run `tied-top-pay`.
- **Ranking with gaps.** The candidate uses a rank that skips numbers after a tie. Ask: "After two people share second place, which place does the next amount take?" Let them run `tied-second-pay`.
- **Joining from the branches.** The candidate starts from the branches, so a branch with no librarians still gives a blank row. Ask: "What does a branch with no librarians look like after the join?" Let them run `empty-branch`.
- **Merging equal rows.** A DISTINCT, or a group on name and pay, folds two librarians with the same name and pay into one. Ask: "Eastgate has two librarians called Sam Lee. How many rows does your query give for them?" Let them run `tied-third-pay`.

## Prerequisites

- Joining two tables on a shared key.
- Grouping rows and comparing each one with its own group.
- Ordering by more than one column.
- Window functions or subqueries, at least in outline.
