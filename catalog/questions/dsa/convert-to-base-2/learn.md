## Pattern

Writing a number in another base, one digit at a time, last digit first.

## Key insight

Every place but the last is worth an even amount, so whether the number is odd fixes the last digit. Subtract that digit and divide by -2. Every other digit moves one place to the right, so the same question starts again on the new number.

## Questions that lead there

1. Show `question`. What does a 1 in each place add? Which places take away?
2. How could you find the text with no cleverness at all? Show `every-text`, then step through it.
3. At 100 the value is already more than 2. Why can't we stop there?
4. How many texts might that be for a billion?
5. Look at what the places are worth. Which ones are odd?
6. So what does 6 being even tell you about its last digit? Show `last-digit`, up to the first grid.
7. Divide every worth by -2. What does each one become? Now show the second grid.
8. Which number do the unknown digits write now? Is its last digit forced too?
9. Show `peel-digits`, then step through it. Before each step, ask for the digit and then for the next number.
10. Show `digit-left-in`. Before the second step, ask what -3 should lead to.
11. In what order did the digits come out? What does the loop write for zero?

## Traps

- **Dividing before subtracting the digit.** Ask what happens to the 1 that was just written. Let them run `six`: it gives 110, not 11010.
- **A digit of -1.** Ask what their language gives for the remainder of -3. Let them run `six`: a minus sign turns up in the answer.
- **Returning the digits in the order found.** Ask where the first digit found belongs. Let them run `thirteen`: it gives 10111, not 11101.
- **Nothing for zero.** Ask how many times the loop runs when the number is 0. Let them run `zero`.

## Prerequisites

- Place value: what each digit of a number is worth.
- Odd and even numbers, negative ones too.
- Dividing a negative number by a negative number.
- Building a string from characters.
