## Pattern

Try every combination of three positions, with a cheap skip when the first check already fails.

## Key insight

With at most 100 values, the number of triples is small enough to check each one. The only real care is the rules: every gap is checked, and a gap equal to its limit is allowed.

## Questions that lead there

1. How many triples are there in a list of 100 values?
2. If the gap between the first two values is already too big, does the third value matter?
3. Which of the three gaps is the one people forget?
4. What does a gap equal to its limit do?
5. Can you tell from the list alone which triples to skip, or do you have to check?

## Traps

- **Forgetting the outer pair.** Ask: "Does the rule about the first and last values still apply?" Let them run `outer-pair-too-far`.
- **Strict comparisons.** Ask: "Is a gap of exactly 1 allowed when the limit is 1?" Let them run `exact-limits`.

## Prerequisites

- Nested loops over indices.
- The absolute difference between two numbers.
