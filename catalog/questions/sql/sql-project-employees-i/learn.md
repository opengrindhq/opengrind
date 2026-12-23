## Pattern

Join three tables through the one that links them, then average each group.

## Key insight

One joined row is one person on one shoot. A shoot with no crew makes no such row, so a plain join leaves it out without a filter. A person on two shoots makes two rows and counts in both averages. Average every row of a shoot, keep the fraction, and round once at the end.

## Questions that lead there

1. Look at the three tables. Who works on Night Ferry, and which shoot has nobody? (picture: studio)
2. The title is in one table and the years are in another. Which table connects them, and on which columns? (picture: matched)
3. Caro is on two shoots. How many joined rows does Caro get, and is that a mistake? (picture: matched)
4. If the join keeps every shoot, what does Glass House's average come to? Do we want that row? (picture: no-crew)
5. We have one row for each person on a shoot. Which column tells the shoots apart, so that we get one row for each? What is Night Ferry's total and head count? (picture: piles)
6. Ada and Ben both have three years. Should both count? What happens if each number of years is counted once? (picture: same-years)
7. Night Ferry has eleven years over three people. What does SQLite give when you divide the sum by the count, and what keeps the fraction? (picture: fraction)
8. Read the final rows aloud. Which shoots are there, and how many decimal places does each average need? (picture: fraction)
9. Could we work out the averages before we look at any title? What would we group by? (picture: averages-first)

## Traps

- **Bringing back shoots with no crew.** The candidate keeps every shoot in the join, so an empty shoot comes back with a blank average. Ask: "What is the average of a shoot with no crew?" Let them run `no-staff-shoot`.
- **Counting equal years once.** The candidate averages the different values, so one of two people with the same years is skipped. Ask: "Two people have six years each. Do both count?" Let them run `repeated-years`.
- **Dividing whole numbers.** The candidate divides the sum by the count and loses the fraction before rounding. Ask: "What does SQLite give for ten divided by three?" Let them run `rounding-case`.

## Prerequisites

- Joining two tables on a shared id.
- Grouping rows, and that a group becomes one row.
- What an average is: the total divided by how many there are.
- Rounding to two decimal places.
