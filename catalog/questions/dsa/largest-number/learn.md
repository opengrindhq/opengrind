## Pattern

Put items in an order by comparing each pair in the way the final result reads, then combine them in that order.

## Key insight

Two pieces belong side by side in the order that makes the bigger join. The test is about the digits that will sit next to each other, not the value of each number. Once every pair is judged this way, sorting with the test gives the whole answer.

## Questions that lead there

1. Which order of 9 and 34 gives the bigger result, and does the bigger value win?
2. When two numbers have different lengths, which digits end up first in the joined result?
3. Join 3 and 30 both ways. What do you notice?
4. Does the order of two numbers depend on the other numbers in the list?
5. What would the joined result begin with if every number were zero?

## Traps

- **Sorting by value.** Ask which of 9 and 34 should come first once they are joined. Let them run `nine-thirty-four`.
- **Sorting as text.** Ask whether 12 or 121 should come first, and why. Let them run `prefix-pair`.

## Prerequisites

- Sorting with a custom comparison.
- Joining strings and reading digits in order.
