## Pattern

Find the two biggest values in one pass, then combine them.

## Key insight

Each value is reduced by one, and every reduced value is zero or more. So a pair of bigger values always makes a bigger product. The best pair is therefore the two largest values, and only those two need to be kept while the list is walked.

## Questions that lead there

1. Work out the answer for four values by hand. Which two give the biggest product?
2. Does reducing by one ever change which of two values is bigger?
3. If you knew the two largest values, would you need any other value?
4. How many pairs would checking every one take for 500 values?
5. While you walk the list, what must you remember about the values you have already seen?

## Traps

- **Keeping only one copy of the largest value.** Ask: "What if the largest value shows up twice? Can both copies be used?" Let them run `duplicate-max`.
- **Losing the old largest value.** Ask: "When a bigger value arrives, where does the old biggest one go?" Let them run `small-then-large`.
- **Pairing a position with itself.** Ask: "Does the question allow one position to stand in for both values?" Let them run `wide-values`.

## Prerequisites

- Scanning a list once while keeping running values.
- Comparing values and updating a best answer as you go.
