## Pattern

Two separate winners, each the first row of its own sorted groups, stacked in one column.

## Key insight

The two halves use different scores. Every score counts for the member, and only February's scores count for the film. So work out each half on its own, cut each to one row with a sort that also settles ties, and stack the two rows without comparing them.

## Questions that lead there

1. Look at the scores. Which of them count for the member, and which count for the film? (picture: three-tables)
2. Put each member's scores together and count them. Who has the most? (picture: most-scores)
3. Omar and Lena have the same count. What must the sort look at next, so that Lena always comes first? (picture: most-scores)
4. Now the film. Gravel has a score from the February of an earlier year. Does it stay? Do Opal's January and March scores? (picture: february-only)
5. Average the stars of each film's February scores. Which films are level, and which one do we keep? (picture: best-average)
6. Suppose one February filter covers both halves. Who wins the member half then? And if there is no filter at all, which film wins? (picture: one-rule)
7. Each half is now one row with one column. How do we put the two rows in one column? (picture: stack)
8. A member and a film are both called Carmen, and both win. How many rows should come back? (picture: same-words)
9. If no score is in February, how many rows does the film half give? What is the answer then? (picture: quiet-february)

## Traps

- **February for both halves.** The candidate filters the scores once, then counts and averages what is left. Ask: "Does a March score count toward a member's total?" Let them run `outside-february`.
- **No February filter.** The candidate averages every score a film has. Ask: "Which of Opal's scores may the average use?" Let them run `ties-and-dates`.
- **The tie on the count goes the wrong way.** The sort takes the last name, or does not look at the name at all. Ask: "Two members gave two scores each. Which one does your sort put first, and why?" Let them run `tied-raters`.
- **The tie on the average goes the wrong way.** The same slip in the film half. Ask: "Two films have the same average. What decides between them?" Let them run `tied-films`.
- **A repeated name is dropped.** The candidate stacks the rows with a plain UNION. Ask: "What does UNION do with two rows that read the same?" Let them run `shared-name`.

## Prerequisites

- Joining two tables on a shared key.
- Counting and averaging the rows of each group.
- Reading the month from a text date.
- Sorting by more than one column.
