## Pattern

Dynamic programming over two states: a choice whose next pick is added, and a choice whose next pick is taken away.

## Key insight

Two choices with the same next sign gain or lose the same from every later number. The lower one can never catch up. So only the best score of each kind has to be kept.

## Questions that lead there

1. Show `question`. Is the 8 good or bad for the score? What does that depend on?
2. How would you find the best score with no cleverness at all? Show `choices`, then step through it.
3. How many choices are there for 100,000 numbers?
4. In that picture, the 6 has just been read. One choice kept only the 2, the other only the 6. What can each do next?
5. Can the 2 ever catch up with the 6? So which one do you need to keep?
6. How many kinds of choice are there, if all that matters is the next sign?
7. A new number arrives. What are the two ways to end up with a choice whose next pick is added? And one whose next pick is taken away?
8. Before any number, what is the best score of each kind?
9. Show `two-scores`, then step through it. Why does the 6 replace the 4? Why does the 2 replace the 3?
10. At the end, which of the two scores is the answer, and why is it never the other one?

## Traps

- **Only trying neighbours.** A choice may skip numbers. Let them run `skip-the-dip`.
- **Keeping every number.** A small first number makes a large second one count against the score. Let them run `lone-peak`.
- **Returning the wrong score.** A choice that ends on a number taken away is better without it. Returning the even score gives 0 on `one-number`.

## Prerequisites

- Running totals over a list.
- Choosing the better of two options at each step.
