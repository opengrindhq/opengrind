## Pattern

One pass over the positions, with a simple test on each one.

## Key insight

A position is special exactly when it divides the length. With at most 50 positions, testing each one against the length is cheap and leaves nothing out.

## Questions that lead there

1. For a list of length 6, which positions are special? Why those?
2. Is the length itself ever special? Is position 1?
3. How many positions would you have to test, at most?
4. Can you say which positions to test without checking every one?
5. If you did use pairs of divisors, what would happen when a position is paired with itself?

## Traps

- **Counting a self-paired position twice.** Ask: "What happens when the two numbers in a pair are the same?" Let them run `square-four`.

## Prerequisites

- Division with no remainder.
- Positions counted from 1, when the list is stored from 0.
