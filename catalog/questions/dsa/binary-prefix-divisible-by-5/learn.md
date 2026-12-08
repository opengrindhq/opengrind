## Pattern

Carry a small state from one step to the next. Each new bit updates the state, so the whole number never has to be kept.

## Key insight

Divisibility by 5 depends only on the remainder. Appending a bit maps the old remainder to the new one: double it, add the bit, take the result modulo 5. Five possible states are enough for any length of input.

## Questions that lead there

1. Write out the first few prefixes as numbers. How big do they get?
2. Does the answer for a prefix need the whole number, or only part of it?
3. When a bit is added, which part of the old number changes, and how?
4. What is the smallest state you need to keep between bits?

## Traps

- **The newest bit alone.** Ask what the earlier bits contribute to the value. Let them run `lone-bits`.
- **Fixed-width integers.** Ask what happens when a prefix is longer than the integer holds. Let them run `thirty-three-bits`.

## Prerequisites

- Binary numbers and how a new bit shifts the value.
- Remainders and modular arithmetic.
