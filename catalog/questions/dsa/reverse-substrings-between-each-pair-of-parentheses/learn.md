## Pattern

Nested groups that each change the order of what is inside them.

## Key insight

A pair's letters are reversed after any pair inside them is settled. Either settle each pair when it closes, or jump across it once and walk its letters backwards.

## Questions that lead there

- If a pair sits inside another pair, which of the two reversals happens first?
- When you reach an opening bracket, can you find where its matching bracket is without scanning again?

## Traps

- Reversing only the outermost pairs leaves the pairs inside them unchanged: `outer-first-trap`.
- Jumping to the partner bracket without turning around copies too little: `plain-pair`.
- Treating an outer pair that holds two smaller pairs as one flat run of letters: `mixed-depth`.

## Prerequisites

Stacks for matching brackets, and reading a string by index.
