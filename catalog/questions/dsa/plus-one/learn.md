## Pattern

Working through a number's digits from the right, with a change that spreads only as far as it has to.

## Key insight

Adding one changes only the last digit, unless that digit is nine. A nine turns to zero and passes the change to the digit on its left. The change stops at the first digit that is not nine.

## Questions that lead there

1. When does the last digit change, and when does it not?
2. What does a nine become, and what must happen to the digit next to it?
3. How do you know when to stop moving left?
4. What is different about the answer when every digit was nine?

## Traps

- **Forgetting the leading one.** Ask how many digits the answer has when every digit is nine. Let them run `all-nines`.
- **Carrying one place only.** Ask what happens when the digit to the left is nine too. Let them run `carry-chain`.
- **Mixed zeros and nines.** Ask whether a zero in the middle can stop the change. Let them run `zero-then-nines`.

## Prerequisites

- Reading a list of digits from either end.
- Place value in the decimal system: why a digit ten is not a valid digit.
