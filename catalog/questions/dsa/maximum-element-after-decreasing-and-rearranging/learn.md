## Pattern

Put the values in a useful order, then give each one the largest value the rules allow.

## Key insight

Once the values are in order, the highest a value can be depends only on the value before it: it can be at most one more than that. Because a larger value earlier never blocks a later one, the best choice at each step is always the highest one allowed.

## Questions that lead there

1. What must the first value of the final list be?
2. If you could pick the order freely, which value would you put right after the 1?
3. Does a large value placed early ever make the list worse?
4. Which value limits the next one: its own size, or the one before it after that was lowered?
5. In what order would you visit the values to see that limit clearly?

## Traps

- **Capping the largest value at the length.** Ask: "Could four values that are mostly 1 really climb to 4?" Let them run `ones-and-one-big`.
- **Comparing with the value before it, as it was before lowering.** Ask: "Once the second value is lowered, what does the third one have to match?" Let them run `trap-neighbor`.

## Prerequisites

- Sorting a list.
- Greedy choices: taking the best option that still follows the rules.
