## Pattern

Comparing a group's average with the average of a larger group it belongs to: group once for the larger one, join it back, then group again for the smaller one.

## Key insight

The two averages in each verdict come from different sets of slips. The company average is one number a month, built from every slip of that month, so work it out on its own. Join it back to the slips by month, and each month-and-crew group then holds both averages to compare.

## Questions that lead there

1. Here are eight slips over two months. How many verdicts do we owe, and why is there none for the engine crew in the second month? (picture: meet)
2. Which slips go into the company average for the first month, and what is it? (picture: month-figure)
3. Suppose we take one average over all eight slips instead. Which crews get a wrong verdict, and why? (picture: one-for-all)
4. We could average the three crew averages of the first month instead of its five slips. How often does the engine crew count each way? (picture: slips-or-crews)
5. When would those two ways give the same number? (picture: slips-or-crews)
6. The monthly averages sit in a table of their own. How does each slip find the right one, and does any slip get lost or repeated? (picture: attach)
7. Every slip now carries its month's average. What do we group by to get one row for each verdict, and what happens to the company average in a group? (picture: crew-average)
8. In the second month both crews match the company average. What does a CASE with only above and below say about them, and how do you fix it? (picture: verdict)

## Traps

- **One average for the whole table.** The company average ignores the month, so a month with higher pay spoils the verdicts of the others. Ask: "Which months' slips are in the number you compare a March crew with?" Let them run `two-uneven-months`.
- **Averaging the crew averages.** The company average is built from the crews, so a crew with one slip weighs as much as a crew with three. Ask: "Does each slip count once in your company average?" Let them run `uneven-headcount`.
- **No branch for a tie.** A crew that matches the company average falls into the last branch and reads below. Ask: "What does your CASE say when the two averages are equal?" Let them run `equal-averages`.

## Prerequisites

- Averages over a group with AVG.
- Grouping rows by two columns at once.
- Joining a grouped result back to the rows it came from.
- Choosing between values with CASE, and what ELSE catches.
