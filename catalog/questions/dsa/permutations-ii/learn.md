## Pattern

Build the arrangement one position at a time, and skip the choices that would only repeat a branch already explored.

## Key insight

Equal values are interchangeable. If you sort them, the first unused copy of a value is the only one that needs a branch. A later copy is a repeat, unless the earlier copy is in use at this position.

## Questions that lead there

1. How many arrangements does a list of eight different values have?
2. With repeated values, do two orderings always give different arrangements?
3. If two copies of the same value swap places, what changes in the arrangement?
4. What would make the copies of a value easy to tell apart, so a rule can pick one of them?
5. At one position, after you have used the first copy of a value, what happens if you pick the second copy too?
6. How do you know whether the earlier copy is still available at this point in the search?

## Traps

- **Keeping every ordering.** Copies that swap places return the same arrangement twice. Let them run `trap-duplicate-branches`.
- **Skipping too much.** A later copy is valid when the earlier copy is in use. Let them run `trap-skip-without-used`.
- **Returning the live list.** The result must hold a copy of the arrangement at each leaf. Let them run `all-same-long` and check the count.

## Prerequisites

- Recursion and backtracking: trying a choice, going deeper, and undoing the choice.
- Sorting a list so equal values are together.
- Why a used flag per position works better than removing values from a list.
