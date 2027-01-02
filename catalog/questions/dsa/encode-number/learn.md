## Pattern

Writing a number in binary by halving, one digit at a time, last digit first.

## Key insight

The remainder by 2 is the last binary digit, and halving removes that digit. The first digit is always 1, so stop when 1 is left and the digits found are the code.

## Questions that lead there

1. Show `question`. Use the rule on 4: what is one more, how is it written in binary, and what is left?
2. How do you add one to a binary number? Try 11.
3. Show `count-up`, then step through it. Before each step, ask which digits will change.
4. How many steps would that take for a billion?
5. Show `first-digit` with the numbers cut in two. What do you notice about the first digits? Could one ever be 0? Then show the rest of it.
6. What is each place in a binary number worth? Which places count twos?
7. So if you divide 9 by 2, what does the 1 left over tell you?
8. The 4 full twos are still to write. What question is that?
9. Show `halving`, then step through it. Before each step, ask what will be left over. Why do we write the zeros?
10. Why stop at 1, and not at 0?
11. The digits of 9 are found as 1, 0, 0. What must happen before you return them?

## Traps

- **Returning the digits in the order found.** Ask where the first digit found belongs. Let them run `example-1`: it gives 10, not 01.
- **Going on until 0.** Ask which digit the last pass writes. Let them run `example-3`: it gives 11, not 1.
- **Losing the zeros after the leading 1.** Subtracting its value and writing what is left gives a number, not a code. Let them run `eight`: it gives 1, not 001.
- **Returning 0 for zero.** Ask how many digits are left after the first digit of 1 is removed. Let them run `zero`: the code is empty.

## Prerequisites

- Division with a remainder.
- Place value: what each digit of a number is worth.
- Building a string from characters.
