## Pattern

A running maximum: scan once from the left, keep the largest number so far, and add it for each single step.

## Key insight

A jump is a row of single steps, each paid the number the jump left from. The most a step can be paid is the largest number at or before it. Stopping only at each new largest number pays every step that much.

## Questions that lead there

1. Show `question`. What does the jump in the picture score? What would one jump all the way to the end score?
2. Say the last jump lands on index `j`. Where could it have started, and what do you need to know about each start?
3. Show `every-start`, then step through it. How many totals does the last row need?
4. How many totals is that for 100,000 numbers?
5. A jump of 4 places leaves a 3. If you walked those places one at a time, what would each one be worth?
6. Show `split`, one plan at a time. What changes for the later steps when you stop at the 1? And at the 4?
7. Pick one single step. Which indices could pay for it, and which could never?
8. So what is the most that step can be paid? Show `pay-each-step`, then step through it.
9. Once the 4 has beaten the 3, can the 3 ever be the better payer again?
10. Look at the green boxes in one column. Why are they one real jump?
11. Which number in the array can never pay for anything?

## Traps

- **One jump straight to the end.** Ask: "What if a later number is larger than the first?" Let them run `late-peak-trap`.
- **Stopping at every index.** Ask: "What does stopping at a smaller number do to the steps after it?" Let them run `falling`.
- **Paying for a step out of the last index.** Ask: "How many single steps are there?" Let them run `tail-spike`.
- **Adding before updating the largest number.** Ask: "Can a number pay for the step that leaves it?" Let them run `example-1`.
- **Scoring a jump with the number it lands on.** Ask: "Which end of the jump sets the score?" Let them run `example-1`.
- **A 32-bit total.** Ask: "How large can the total get for 100,000 numbers?" Let them run `random-values`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a largest value while scanning.
- For the slower approach, saving the answers to smaller questions.
