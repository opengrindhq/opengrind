## Pattern

Do what the statement says, step by step, then look for the one place where a digit is dropped.

## Key insight

Turning a number around drops only the zeros at its end, because they land in front, where a zero counts for nothing. If the last digit is not a zero, two turns bring the number back. So does 0, which stays 0.

## Questions that lead there

1. Show `question`. Turn this number around by hand. What do you get?
2. How would you write the whole task in code, following the statement? Show `digit-dropped` at its start, then step through it.
3. In that picture, both zeros of `num` moved. Why did one survive and not the other?
4. Can the second turn bring back a digit that the first turn dropped?
5. What must be true of a number for the first turn to drop nothing? Show `comes-back`, then step through it.
6. Could the second turn ever drop a zero? Which digit of `num` does it put in front?
7. How many digits are dropped when a number ends in several zeros? Show `zeros-dropped`, then step through it.
8. What happens to the number 0? Show `only-zero`, then step through it.
9. Could you now answer without turning anything around?

## Traps

- **Checking that it reads the same both ways.** Ask: "Does 1357 read the same both ways? Must it, to come back after two turns?" Let them run `not-a-palindrome`.
- **Rejecting any zero.** Ask: "Which zeros are dropped on a turn?" Let them run `zero-inside`.
- **Checking only the last digit.** Ask: "Does 0 come back after two turns?" Let them run `zero`.
- **Expecting every number to come back.** Ask: "What does 2050 become after the first turn?" Let them run `trailing-zero-2050`.

## Prerequisites

- Taking the last digit of a number with the remainder after dividing by 10, and removing it with whole-number division.
- Building a number digit by digit, or turning a number into text and back.
