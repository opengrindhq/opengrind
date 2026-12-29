## Pattern

Walk up from `n`, test each number against the definition, and stop at the first one that passes.

## Key insight

For any `n` up to 1,000,000, a balanced number is at most 557,778 away. So testing one number at a time is fast enough, and the real work is getting one test right.

## Questions that lead there

1. Show `question`. Why is 1333 balanced, and why does 1233 fail?
2. Take 1331. What would you write down about its digits to decide?
3. A digit doesn't appear at all. Does that break the rule?
4. What does the rule say about a number with a 0 in it?
5. Now you can test one number. How do you find the smallest balanced one above `n`? Show `walk`, then step through it.
6. In `walk`, why is the last row the answer, and not just any balanced number?
7. What happens if the check starts at the digit 1? Show `zero-skipped`, then step through it.
8. How long is a balanced number that uses the digits 1, 2 and 4? What decides the length?
9. What is the largest balanced number with six digits, and the smallest with seven? Show `gap`, then step through it.
10. So how many numbers might we test at worst?

## Traps

- **Leaving the digit 0 out of the check.** Ask how many times a 0 should appear. Let them run `zero-digit-trap`.
- **Testing `n` itself.** Ask what "strictly greater" means when `n` is already balanced. Let them run `after-22`.
- **Thinking only of 1, 22, 333 and 4444.** Ask whether a balanced number can mix digits. Let them run `example-2`.
- **Stopping at 1,000,000.** That is the limit on `n`, not on the answer. Let them run `longest-gap`.

## Prerequisites

- A loop that runs until a condition holds.
- Getting the digits of a number, from its text or by dividing by 10.
- An array used as a tally, with one place for each digit.
