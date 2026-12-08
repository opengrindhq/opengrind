## Pattern

For each value, look up its partner in a table of counts. Count each pair once, from its smaller value.

## Key insight

A pair of values with gap `k` is fixed by its smaller value. So you do not need to compare every two positions. Count the values first; then each value needs one look-up for the value `k` above it. Repeats of a value do not make new pairs, and a gap of zero means a value must appear twice.

## Questions that lead there

1. How many pairs of positions does a list of 10,000 numbers have?
2. For one value, what number would be its partner? How would you check that quickly?
3. If the same value appears twice, how many different pairs does it make?
4. Which pair does each partner belong to: the smaller value's, or the larger's?
5. When the gap is zero, what is a value's partner?
6. Could a value's partner be the value itself, and what should that count as?

## Traps

- **Counting positions instead of values.** Ask: "If the value 2 appears twice, how many pairs does it make with 7?" Let them run `repeats-trap`.
- **Treating a gap of zero like any other gap.** Ask: "With a gap of zero, what is the partner of 6?" Let them run `zero-k-trap`.
- **Forgetting to skip a value's own position.** Ask: "Can one position pair with itself?" Let them run `one-element`.

## Prerequisites

- Counting with a table, and looking up a key.
- Absolute difference, and what it means for two values to have a gap.
- Nested loops, and why checking every pair costs n squared.
