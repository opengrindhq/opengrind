## Pattern

Track one number through a list of steps, where each step only changes it by one, and only its direction matters.

## Key insight

Each operation changes X by exactly one, up or down. The spelling of the operation (prefix or postfix) and its position in the list do not change the step. So the final value is the count of increments minus the count of decrements.

## Questions that lead there

1. Does the position of the X in `++X` or `X++` change what X becomes?
2. How much does each operation change X?
3. Can X go below zero? What happens to your total if it does?
4. Could you know the answer without tracking X after each step?
5. Which part of each operation tells you the direction?

## Traps

- **Reading only the first character.** Ask: "What is the first character of X++, and what does that operation do?" Let them run `dip-below-zero`.
- **Ignoring the postfix form.** Ask: "Does X++ change X?" Let them run `postfix-only`.

## Prerequisites

- Reading strings and checking whether one contains a character.
- Keeping a running value in a loop.
- Signed integers.
