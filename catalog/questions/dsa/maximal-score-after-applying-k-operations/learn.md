## Pattern

Repeatedly take the best item, then put back a changed version of it that may compete again.

## Key insight

Only the largest current value matters for the next move. A used value comes back smaller, and it may still be the best choice later. So the structure that holds the values has to hand back the largest one quickly, even as values are removed and returned.

## Questions that lead there

1. For one move, which value should you take? Does the choice change after the first move?
2. After you use a value, what does it become? Can it still be the best choice later?
3. If you sort once and add the first k values, what do you miss?
4. How many times does a naive search scan the list, and how long does that take at the limits?
5. What does the rounding rule do to a value that is not a multiple of three?

## Traps

- **Taking the largest starting values once.** Ask: "Is a used value ever worth taking again?" Let them run `reuse-wins`.
- **Rounding down.** Ask what the statement says about the new value. Let them run `single-twice`.

## Prerequisites

- Sorting and ordering values.
- Priority queues, or any structure that gives the largest value quickly.
