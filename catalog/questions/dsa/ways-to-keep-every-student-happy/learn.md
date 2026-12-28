## Pattern

Fix the group's size, and every student's choice is forced. Then walk the sizes in order, with a count of the students at each threshold and a running total of those below.

## Key insight

For one size, a student below it must be picked, a student above it must stay out, and a student exactly at it can't be happy. So each size gives at most one group. It works when nobody is at the size and the number below it equals the size.

## Questions that lead there

1. Show `question`. If the group has two students, is the student with threshold 3 happy when picked? And when left out?
2. How many different groups does a class of 100,000 have? Can we test them all?
3. Show `one-student`. For each size, how many ways can this student be happy?
4. What is special about the size that equals the threshold?
5. So once the size is fixed, how many groups could possibly work?
6. What two things must be true for a size to work? Show `try-sizes`, then step through it.
7. Look at size 3 there. The count matches, so why does it fail?
8. What does each size read again? When the size grows by one, which students are newly below it?
9. How can we know how many students are at each threshold? Show `tally`, then step through it.
10. How do we get the number below the next size without reading the class? Show `walk-sizes`, then step through it.
11. Which is the last size to try, and why does it always work?

## Traps

- **Checking only the count below.** Ask whether a student at exactly the group's size can be happy. Let them run `single-zero`.
- **Checking only that nobody is at the size.** Ask how many students must be picked, and whether the group has room for exactly them. Let them run `zeros-all`.
- **Stopping one size short.** Ask whether the whole class is a group too. Let them run `ones`.
- **Starting at size 1.** Ask what happens when nobody is picked. Let them run `top-all`.

## Prerequisites

- Arrays and a single pass over them.
- Using a value as a position in a list, to count.
- Keeping a running total.
