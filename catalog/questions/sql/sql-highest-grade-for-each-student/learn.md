## Pattern

Choosing one best row per group, when the group's rows can be ordered and some values are missing.

## Key insight

Drop the missing marks first. Then order each pupil's real marks from highest to lowest, with the smaller class id breaking equal marks. The first row for each pupil is the answer.

## Questions that lead there

1. Take pupil 1 in the example. Which of their marks is the highest, and in which class?
2. Pupil 2 has a NULL in class 3. Should that NULL be compared with 4.5, and why or why not?
3. If a pupil has a NULL in one class and a real mark in another, which row should be the answer?
4. Pupil 1 in the tie-across-classes dataset has 8.0 in classes 5 and 2. How many rows should this pupil give, and which class decides?
5. How would you list each pupil's marks from best to worst, so the first one is the row you want?
6. Once the marks are in that order, how do you keep only the first row for each pupil?
7. What should happen to a pupil whose marks are all NULL? At which step would you remove them?

## Traps

- **Ties returned twice.** They keep every class that shares the top mark. Ask: if pupil 1 has 8.0 in two classes, how many rows should come back for that pupil? Run `tie-across-classes`.
- **NULL taken as a mark.** They treat a NULL as if it were a mark, for example by sorting it as the highest. Ask: pupil 5 has NULL in two classes and a real mark in one. Which row should be kept? Run `null-mark`.
- **Pupils with only NULLs.** They still return a row carrying a NULL mark. Ask: what should a pupil with no real mark show in the result? Run `all-null-pupil`.
- **Sorting by class first.** They take the smallest class and forget the mark. Ask: pupil 10 has marks in classes 9, 3 and 6. Which class should the answer show, and why? Run `top-in-high-class`.

## Prerequisites

- Filtering out empty values with IS NOT NULL.
- Ordering rows on two columns with ORDER BY, one ascending and one descending.
- Numbering rows within each group.
- Keeping one row per group.
