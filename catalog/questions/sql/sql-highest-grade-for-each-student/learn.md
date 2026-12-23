## Pattern

Choosing one best row for each group, when two rows can be equally good and some values are missing.

## Key insight

The answer is a whole row, so choose rows, not values. Drop the missing marks first. Then put each pupil's marks in order, highest first, with the smaller class id first when marks are equal. The first row of each list is the answer.

## Questions that lead there

1. Look at pupil 21's rows. Which one row should come back, and what about pupil 23? (picture: marks-by-hand)
2. Say we take the smallest class and the highest mark of each pupil. Is the row we get for pupil 21 in the table? (picture: apart)
3. Which rows can never be anyone's best mark? If they go first, what is left for pupil 23? (picture: real-only)
4. What splits the rows into one list for each pupil, and what puts the best mark first? (picture: two-numberings)
5. Pupil 21 has the top mark in two classes. If equal marks share a place, how many rows are in first place? (picture: two-numberings)
6. What must the sort also say, so that exactly one of the tied classes comes first? (picture: two-numberings)
7. Why can the filter on the number not sit in the query that makes the number? (picture: first-of-list)
8. If the missing marks stay in, what is first in pupil 23's list? (picture: filter-forgotten)

## Traps

- **Taking the class and the mark apart.** They return the smallest class id beside the highest mark. Ask: "Pupil 10 has marks in classes 3, 6 and 9, and the best is in class 9. Which class does your query give?" Let them run `top-in-high-class`.
- **Keeping every tied class.** They use a rank where equal marks share a place, and keep first place. Ask: "Pupil 1 has 8.0 in classes 2 and 5. How many rows should come back?" Let them run `tie-across-classes`.
- **Leaving the missing marks in.** They order all the rows and keep the first of each pupil. Ask: "Pupil 7 has only NULL marks. What is first in that pupil's list?" Let them run `all-null-pupil`.

## Prerequisites

- Filtering out missing values with `IS NOT NULL`.
- Ordering rows by two columns, one descending and one ascending.
- Grouping rows, and why a group collapses them to one row.
- What a window function is, at least in outline.
