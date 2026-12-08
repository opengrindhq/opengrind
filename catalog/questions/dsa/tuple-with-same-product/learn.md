## Pattern

Group the pairs by a shared value, then count the tuples that come from each group.

## Key insight

A valid tuple is two different pairs with the same product. In a group of k pairs, any two different pairs make a tuple, and each pair can be written in two orders. So each group contributes 4 times k times (k minus 1) tuples.

## Questions that lead there

1. A tuple is built from two pairs. What must the two pairs have in common?
2. For one product, how many pairs of numbers give it? Can two pairs with that product share a number?
3. If k pairs give one product, how many ways are there to choose two different pairs from them?
4. Once two pairs are chosen, how many orders are there for the numbers inside each pair, and for the two pairs themselves?
5. Do you need all four numbers together to count, or can you count the pairs first?

## Traps

- **Ignoring the order of the pairs.** Ask: "If the first pair and the second pair swap places, is that a new tuple?" Let them run `two-matching-pairs`.
- **Ignoring the order inside a pair.** Ask: "Can 2 and 16 trade places inside the first pair?" Let them run `two-matching-pairs`.

## Prerequisites

- Looping over pairs of positions in a list.
- Counting with a dictionary or hash map.
