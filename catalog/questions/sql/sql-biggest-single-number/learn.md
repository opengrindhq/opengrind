## Pattern

The largest value among those that occur exactly once: group by the value, keep the groups of one, then take the maximum of what is left.

## Key insight

The count has to come before the maximum. A repeated weight must be out of the list before we look for the largest, even when it is the heaviest of all. So the counting goes in a subquery, and the maximum reads its rows from outside. And a maximum over an empty list is still one row, holding NULL, so a table with no single weight needs no special case.

## Questions that lead there

1. Four loaves: which weight is the largest, and how many loaves have it? (picture: heaviest)
2. Can that weight be the answer? What does the question ask for exactly? (picture: heaviest)
3. Look at one row on its own. Can you tell whether its weight repeats? What would you have to do to find out? (picture: groups)
4. After grouping by weight, what does one row stand for, and what does the count beside it tell you? (picture: groups)
5. Which counts should stay? Try "at most two" first, and say which weight the maximum would pick. (picture: which-stay)
6. Now keep only the counts of exactly one. Which weights are left? (picture: which-stay)
7. Suppose you write the maximum in the grouped query itself. How many rows come back, and why? (picture: outer-max)
8. Where can the grouped query go, so that one maximum reads all its rows? (picture: outer-max)
9. Here every weight repeats. What is left after the test, and what should the result look like? (picture: none-left)
10. Suppose you sort the weights that are left and take the first. How many rows come back here? How many does a maximum give? (picture: none-left)
11. Could you put each weight's count beside every loaf and keep all the rows? How would you keep the repeated weights out of the maximum then? (picture: beside)

## Traps

- **Taking the largest weight of all.** The query takes the maximum over every loaf, so a repeated heaviest weight wins. Ask: "How many loaves have the weight you picked?" Let them run `top-repeats`.
- **Letting a pair through.** The test keeps weights that occur up to twice. Ask: "What does the question say about a weight that two loaves have?" Let them run `all-repeat`.
- **A maximum for each group.** The query takes the maximum beside the grouping, so it returns one row for each weight that is left. Ask: "How many groups are left, and how many rows did you get?" Let them run `top-repeats`.
- **No row at all.** The query sorts the single weights and takes the first, so it returns nothing when there are none. Ask: "How many rows come back when every weight repeats?" Let them run `all-repeat`.
- **Zero for nothing.** The NULL is replaced with 0. Ask: "What should come back when there is no loaf to choose?" Let them run `empty-table`.

## Prerequisites

- Grouping rows and counting each group.
- Filtering groups by their count.
- Using a query inside FROM as if it were a table.
- What a maximum does with NULL, and what it gives over no rows.
