## Pattern

Dynamic programming along a row, filled from the end: solve or skip each question, building on the best answers for the questions after it.

## Key insight

Once you reach a question, the choices before it no longer matter. So each question needs one number, the most points from it to the end. Skipping reads the next question's number. Solving adds its points to the number of the first question it doesn't block.

## Questions that lead there

1. Show `question`. What do you gain by solving question 0, and what do you lose?
2. Can you judge a question by its points alone? Try `[[5, 3], [1, 1], [20, 1]]`.
3. If no question is safe to judge, what are the two choices at each one? Which question comes next after each choice?
4. Show `choices`, then step through it. At each box, what does solving give, and what does skipping give? Which boxes ask the same thing?
5. Does the most you can earn from question 4 depend on how you got there? So how often should you work it out?
6. Which answers does a question need: ones before it, or ones after it? So where should you start?
7. What is the most you can earn when no question is left?
8. Show `fill`, then step through it. Before each step, ask where the two arrows will come from and which one wins.
9. Question 3 blocks more questions than are left. Which box should solving it read?

## Traps

- **Ignoring brainpower.** Ask how many questions this solve blocks. Let them run `brainpower-trap`.
- **Comparing only with the next question.** Ask what a solve costs besides the question next to it. Let them run `greedy-next-points-trap`.
- **Landing one question early.** The jump leaves out the plus one, so the last blocked question is solved too. Let them run `repeat-points`.
- **Jumping past the end.** Ask where a solve lands when it blocks more questions than are left. Let them run `skip-is-better`.

## Prerequisites

- Recursion that tries both choices and keeps the better.
- Filling a list from right to left using later entries.
