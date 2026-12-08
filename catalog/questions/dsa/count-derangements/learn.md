## Pattern

Count the small cases, see how each one is built from the cases before it, then build upward. Only the last two values are needed for the next one.

## Key insight

Look at where the largest item goes. That choice leaves either a smaller problem of the same kind, or a problem one size down. So every count depends on the two counts just before it, and a loop that keeps two values finds the answer.

## Questions that lead there

1. How many arrangements of 2 items leave nothing in place? Of 3 items?
2. Pick a place for the last item, other than its own. What happens to the item that was in that place?
3. In that choice, which part of the problem is left over, and how big is it?
4. If each count depends on the two before it, what do you need to remember as you go up?

## Traps

- **Forgetting the modulus.** Ask what the question says to return once the count is very large. Let them run `wrap-13`.

## Prerequisites

- Counting arrangements of a small set by hand.
- Writing a loop that keeps a few values from one step to the next.
- Reducing a large number modulo a prime after each step.
