## Pattern

Scan the list for the first break, a pair of neighbours that does not rise. Then check the only two deletions that could fix it, with one pass each.

## Key insight

Delete any number outside the first break, and its two numbers stay side by side. The break is still there. So the number to delete is one of those two, and nothing else needs to be checked.

## Questions that lead there

1. Show `question`. Does this list rise all the way? Which number would you delete?
2. How would you find that number with no cleverness at all? Show `every-removal`, then step through it.
3. Which two numbers spoiled more than one row?
4. Read the list from the left. Where does it first fail to rise? Show `two-suspects`, only its list.
5. Delete a number that is not in the red pair. What is still side by side? Show the rows ruled out.
6. So how many rows are left to read? Show `one-break`, then step through it.
7. Could you always delete the left number of the pair? Or always the right? Show `either-side`, one list at a time.
8. If a list has only one break, does some deletion always work? Show `both-fail`, then step through it.
9. What should the code return when the walk finds no break?

## Traps

- **Always deleting the right number of the break.** Ask: "Which of the two is really in the way?" Let them run `drop-the-first`.
- **Always deleting the left number of the break.** Ask: "What if the small number is the odd one out?" Let them run `drop-the-second`.
- **Counting the breaks and allowing one.** Ask: "Which deletion fixes this list?" Let them run `two-dips`.
- **Checking only the numbers after the gap.** Ask: "Who is the new neighbour on the left of the gap?" Let them run `two-dips`.
- **Letting equal neighbours pass.** Ask what strictly increasing says about 3, 3. Let them run `triple-equal`.

## Prerequisites

- Comparing each number in a list with the one before it.
- Looping over a list while skipping one position.
