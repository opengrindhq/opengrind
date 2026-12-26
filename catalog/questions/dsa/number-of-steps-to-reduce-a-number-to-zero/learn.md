## Pattern

Simulate a rule that shrinks the value quickly. Following the rule is enough when it takes away a large part of the number every step or two.

## Key insight

One less than an odd number is even, so at least every other step halves until the number reaches one. In binary, each step clears or drops the last digit. That is at most two steps for each digit, so a number up to a million needs at most 38 steps.

## Questions that lead there

1. Show `question`. Is there ever a choice about which step to take?
2. Walk 25 by hand. Show `walk`, then step through it to check.
3. What always comes after subtracting one from an odd number, unless the number is now zero?
4. What would a loop that only subtracts one cost for a million?
5. Write 25 in binary. How can you tell from the last digit whether it is odd? Show `last-digit` at its start.
6. What does subtracting one do to a last digit of 1? What does halving do to a last digit of 0? Step through `last-digit`.
7. How many steps can one digit cost? So how many steps can a number of 20 digits need, at most?
8. Which digit never needs a halving, and why?
9. Does a number that is already zero need any steps?

## Traps

- **Adding a step for zero.** Ask: "Does zero need any steps?" Let them run `already-zero`.
- **Using the number of binary digits as the answer.** Ask what an odd number costs on top of its halving. Let them run `bit-length-trap`.
- **Stopping at one.** Ask whether one still needs its last subtraction. Let them run `one`.
- **Halving an odd number.** Whole-number division hides the subtraction, so its step is never counted. Let them run `odd-run`.

## Prerequisites

- Whole-number division and remainders.
- Simple loops.
- Writing a small number in binary.
