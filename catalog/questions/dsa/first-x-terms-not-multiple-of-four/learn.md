## Pattern

One pass in order that keeps the values passing a simple test, and stops once enough are kept.

## Key insight

We know how many values to keep, not how many to test. So the loop goes by the length of the list, not by `N`. Out of every four values in a row, exactly one is a multiple of 4, so the list keeps filling.

## Questions that lead there

1. Show `question`. What are the next two values after 11?
2. Which of the values 2, 5, 8 and 11 belong in the list? How can code tell that 8 does not?
3. Show `scan`, then step through it. What happens to the list when a value is dropped? What happens to `N`?
4. Why are the values in the list at the end the first `x`, with none missed?
5. If `x` is 3, is it enough to test three values? Show `fall-short`, then step through it.
6. So what should the loop compare with `x`?
7. Show the first four values of `one-in-four`. Four steps later, how much larger is each value? What does that do to its remainder?
8. Reveal the rest of `one-in-four`. About how many values does the loop test to keep `x` of them?

## Traps

- **Looping over `N` from 0 to `x - 1`.** Ask: "How many of those values are kept?" Let them run `three-terms`.
- **Testing `N` instead of the value.** Ask: "For N = 2, which number has to be a multiple of 4?" Let them run `two-terms`, where this keeps 8.
- **Putting a fixed limit on `N`.** Ask: "How many values are kept from the first 100,000?" Let them run `max-terms`.

## Prerequisites

- A loop that stops on the length of a list.
- The remainder operator, and what remainder 0 means.
