## Pattern

Replace each number on its own, and keep a running minimum of the new values.

## Key insight

A new value that loses to a smaller one can never be the answer. So one pass that remembers a single value is enough. Dividing by 10 gives the digits without text: the remainder is the last digit.

## Questions that lead there

1. Show `question`. What does each number become?
2. Take 38, 205, 9 and 40. Which is the smallest number? Which has the smallest new value?
3. So can you pick one number first and replace only that?
4. What is the plainest way to do what the question says? Show `new-list`, then step through it.
5. Divide 205 by 10. What is the remainder, and what is left?
6. How do you get the next digit, and when do you stop? Show `cut-digits`, then step through it.
7. Look back at the new list. Once you have seen an 11 and then a 7, could the 11 still be the answer?
8. So how many new values do you need to remember? Show `running-best`, then step through it.
9. What should the smallest so far hold before the first number?

## Traps

- **Picking the smallest number first.** Ask: "What do 5 and 10 each become?" Let them run `shuffled-small`.
- **Adding only the last two digits.** Ask what their code does with four digits. Let them run `thousands-trap`.
- **Stopping at a digit that is 0.** Ask what is still left after the first division of 1000. Let them run `thousands-trap`.
- **Not starting the total again.** Ask what the total holds when the second number begins. Let them run `example-1`.
- **Replacing a new value again.** 999 becomes 27, and it stays 27. Let them run `equal-pair`.

## Prerequisites

- Going through a list with a loop.
- Division with a remainder.
