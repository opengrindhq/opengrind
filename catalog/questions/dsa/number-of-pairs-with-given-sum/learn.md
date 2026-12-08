## Pattern

Count with a lookup: for each value, count its partners among the values already seen.

## Key insight

A pair is counted when its later position is reached. The partner needed is the target minus the current value, and the number of earlier copies of that partner is how many pairs this position makes. The counts matter, because repeated values make several pairs.

## Questions that lead there

1. How many pairs are there in an array of 100,000 values? How long would checking each one take?
2. When you reach a value, which earlier values could pair with it? What is the partner?
3. If a value appears three times before, how many pairs does its partner make with it?
4. What do you need to know about the earlier values to count the pairs in one step?
5. What happens when a value is its own partner, such as two 3s with a target of 6?
6. What is the largest answer this can give? Which integer size holds it?

## Traps

- **Keeping only which values have appeared.** Ask: "The array has two 1s and one 2, and the target is 3. How many pairs are there?" Let them run `repeats-count`.
- **Halving a total to remove double counts.** Ask: "Three 2s with a target of 4: how many pairs are there, and what does halving give?" Let them run `same-value-half`.

## Prerequisites

- Maps from a value to a count.
- Pairs of positions, and counting each pair once.
