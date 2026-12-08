## Pattern

Cut the problem at each place where the last step could be. Solve the two sides on their own, then combine every pair of their answers.

## Key insight

The last operation in any grouping is one operator. Once it is chosen, the expression splits into two smaller expressions, and each one has its own set of values. So the answer for an expression is built from the answers for smaller pieces, and each piece is a contiguous part of the text.

## Questions that lead there

1. Which operation runs last in a grouping? Can it be any of the operators?
2. If that operator is the last one, what do the two sides look like?
3. How many values does each side have, and how do you combine them?
4. Can the same piece of text come up under different cuts? What would you store to avoid working it out twice?
5. What is the simplest piece, the one where no further cut is possible?

## Traps

- **Going from left to right.** One pass gives one value, but parentheses can change the order. Let them run `precedence-trap`.
- **Only grouping from the left.** A grouping whose right side is more than one number is still valid. Let them run `right-group-trap`.
- **Keeping one entry per value.** The answer has one entry per grouping, so a shared value appears more than once. Let them run `triple-sum`.

## Prerequisites

- Recursion over a split point, with a base case.
- Arrays and nested loops over the values of two sides.
