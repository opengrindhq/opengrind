## Pattern

Build a set of answers one item at a time, always from a moving starting point, then undo the last item to try the next.

## Key insight

If each new number must be larger than the last one, every set is built in exactly one order. Nothing is repeated and nothing is missed when the loop runs all the way to n.

## Questions that lead there

1. List all pairs from 1 to 3 by hand. How do you make sure you miss none?
2. Once you have picked 2, which numbers are still allowed next?
3. Can the same number come up twice in one choice? What would have to change to allow it?
4. What is the last number you are allowed to pick, and where does your loop stop?
5. When a choice is full, what do you save, and what do you undo to continue?

## Traps

- **Missing the last number.** Ask whether any choice can include n. Let them run `three-all`.
- **Repeats.** Ask whether one number may appear twice in a choice. Let them run `repeats-trap`.
- **Saving the live list.** Ask what a saved answer looks like if the same list keeps changing. Let them run `three-pick-one`.

## Prerequisites

- Loops with a start and an end.
- Recursion that undoes its own changes before it returns.
