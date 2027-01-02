## Pattern

Take a number apart digit by digit, then use the remainder of one division to test whether it divides evenly.

## Key insight

Full rows of the digit sum never decide anything. Only what is left over after them does, and one division gives that.

## Questions that lead there

1. Show `question`. What do we need to know about `x` before we can test anything?
2. Divide 14 by 10. What is left over, and what is the result? How does that help us get the digits?
3. When do we know that every digit has been added? Show `add-up`, then step through it.
4. What does it mean for 14 to divide evenly by 5? How could you check it by only adding?
5. Show `step-past`, then step through it. How do we know the answer is -1?
6. Before stepping through `step-onto`: where will the last row end for 81?
7. How many steps would this count take for `x = 100`, where the digit sum is 1?
8. Which of the rows decided the answer? Show `one-division`, then step through it.
9. How do you write "nothing is left over" in code?
10. Now run the whole thing on 100. What do the zeros do? Show `three-digits`, then step through it.
11. Can the digit sum ever be 0 here? Why does that matter?

## Traps

- **Assuming two digits.** Tens plus ones works up to 99. Ask what it adds for a number with three digits. Let them run `top-value`.
- **Dividing what is left after the loop.** The loop cuts its copy down to 0, and 0 divides evenly by everything. Ask which number the question is about. Let them run `example-3`.
- **Dividing the wrong way round.** Ask which number should be made of whole copies of the other. Let them run `twelve`.
- **Adding the digits again.** For 19 the digits add up to 10, and that is the digit sum, though it has two digits. Going on to 1 gives the wrong answer. Let them run `nineteen`.

## Prerequisites

- Division with a remainder, and the `%` operator.
- A loop that runs until a number reaches 0.
