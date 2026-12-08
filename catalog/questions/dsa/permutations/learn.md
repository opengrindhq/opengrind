## Pattern

Build an answer one step at a time, and take each step back to try the next choice.

## Key insight

Each place in the ordering has a choice among the values not used yet. Trying each choice in turn, and undoing it before the next one, visits every ordering exactly once.

## Questions that lead there

1. How many choices are there for the first place? For the second?
2. When is an ordering finished, and what should you do with it?
3. After one full ordering is saved, what must change before you can build the next one?
4. Why does the same list get shared by every branch, and what happens if you save it without copying?

## Traps

- **Only rotating the list.** Ask: "How many rotations does a list of three values have?" Let them run `three-trap`.
- **Swapping without swapping back.** Ask what the list looks like after a recursive call returns. Let them run `four-trap`.
- **Forgetting the single value.** Ask how many orderings one value has. Let them run `single-value`.

## Prerequisites

- Recursion, or a loop that calls a helper function.
- Taking a choice back out of a list (push and pop, or swap and swap back).
