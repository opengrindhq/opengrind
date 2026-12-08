## Pattern

One pass from left to right that keeps a count of what is still waiting for a partner.

## Key insight

A closing bracket that finds an opening bracket waiting always pairs with it, and pairing never hurts. So each closing bracket either pairs with a waiting opening bracket or costs exactly one insertion. Every opening bracket still waiting at the end costs one insertion as well.

## Questions that lead there

1. Which brackets can be paired with no insertion at all?
2. What must happen to a closing bracket when no opening bracket is waiting?
3. Does the order of the brackets change the answer? Compare `)(` with `()`.
4. What do you need to remember as you walk past each bracket?
5. What happens to an opening bracket that never meets a closing one?

## Traps

- **Comparing the totals.** Ask whether the order of the brackets matters. Let them run `swapped-pair`.
- **Counting only the closing brackets.** Ask what happens to the brackets still open at the end. Let them run `opens-only`.
- **Trusting a balanced total.** Ask whether equal numbers of each bracket always mean no moves are needed. Let them run `net-zero-trap`.

## Prerequisites

- Strings and a single pass over them.
- Matching brackets with a count or a stack.
