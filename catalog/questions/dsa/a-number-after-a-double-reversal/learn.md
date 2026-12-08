## Pattern

Simulate the process exactly, then look for the one case where information is lost.

## Key insight

Turning a number around only loses information when its last digit is zero, because that zero ends up in front and is dropped. Without that loss, two turns bring the number back.

## Questions that lead there

1. What happens to each digit on one turn?
2. Which digits can disappear, and in what position?
3. If a digit is lost on the first turn, can the second turn bring it back?
4. What does a number ending in a nonzero digit do under two turns?
5. Are zeros in the middle of a number lost?

## Traps

- **Checking for a palindrome.** Ask: "Does 1357 read the same both ways? Must it, to come back after two turns?" Let them run `not-a-palindrome`.
- **Treating zero like a number that ends in zero.** Ask: "Does 0 come back after two turns?" Let them run `zero`.
- **Rejecting any zero.** Ask: "Which zeros are actually lost on a turn?" Let them run `zero-inside`.
- **Forgetting the zero at the end.** Ask: "What does 2050 become after the first turn?" Let them run `trailing-zero-2050`.

## Prerequisites

- Taking the last digit of a number with the remainder after dividing by 10.
- Building a number digit by digit.
