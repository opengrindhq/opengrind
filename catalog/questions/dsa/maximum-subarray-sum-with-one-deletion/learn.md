## Pattern

Walk the array once, and keep the best result for each of a few states that the walk can be in at each position.

## Key insight

A deletion can only happen once, so each position has two possible states: no deletion yet, or the deletion already used. A deletion at the current value leaves the best part that ended just before it, so the second state only needs the first state's value from the step before.

## Questions that lead there

1. What is the best part that ends at the first value?
2. For the second value, what are the two ways a part could end there?
3. If the second value is deleted, what remains?
4. Can a value that drags a sum down be useful to delete? Give an example.
5. What must the answer keep at least one of?
6. If every value is negative, what is the answer?

## Traps

- **Ignoring the deletion.** Ask: "If the -7 were removed, what would the best part be?" Let them run `deletion-pays`.
- **Letting everything be deleted.** Ask: "Can the result be empty? What must remain?" Let them run `all-negative-pair`.

## Prerequisites

- The best part of an array that ends at each position, in one pass.
- Keeping more than one running value at once, one per state.
