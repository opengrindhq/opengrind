## Pattern

A count that has to match a digit. Work out the rule for the last digit from the count alone, then check the size.

## Key insight

The last digit of a sum of `c` numbers that each end in `k` depends only on `c`, and it repeats every ten counts. So only ten counts need checking. For each one, the digit has to match, and the smallest possible sum has to fit.

## Questions that lead there

1. Start with only the last digit. If you add three numbers that each end in 4, what does the total end in?
2. Can the count be bigger than ten and still give a new last digit?
3. For a count that gives the right last digit, what is the smallest total it can make?
4. Is there a reason to try a count other than the smallest one that matches?
5. What should happen when none of the counts works?

## Traps

- **Taking the biggest piece that fits.** Ask what the leftover can be made of. Let them run `seven-copies`.
- **Checking only the size.** Ask whether a total of 2468 can end in 6. Let them run `digit-trap`.

## Prerequisites

- The last digit of a sum, and how multiplying by a count changes it.
- Modular arithmetic at the level of "same last digit".
