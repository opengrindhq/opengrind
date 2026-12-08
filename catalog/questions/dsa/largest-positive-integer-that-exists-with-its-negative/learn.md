## Pattern

Pair each value with its opposite, using a lookup instead of a second loop.

## Key insight

A positive value has a partner only if its negation is also present. Store all the values once. Then each positive value checks for its partner in one step, and the answer is the largest one that passes.

## Questions that lead there

1. Each value has exactly one possible partner. What is it?
2. If you look at one value, how much of the list do you need to scan to find its partner?
3. What structure can you fill once so that each partner check is fast?
4. Why can you ignore negative values when you pick the answer?
5. Among the valid values, which one must you keep?

## Traps

- **Returning the first pair found.** Ask whether an earlier value is always the bigger one. Let them run `first-pair-trap`.
- **Returning 0 when nothing matches.** Ask what the statement says to return when there is no answer. Let them run `no-pair-trap`.

## Prerequisites

- Lists and a single pass over them.
- Storing values for quick membership checks.
