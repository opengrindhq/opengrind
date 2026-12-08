## Pattern

Put the values in order, then decide which neighbours to group together.

## Key insight

Each pair gives only its smaller value, so a big value should never be paired with another big value if a small one can take its place. Once sorted, pairing neighbours does exactly that: every value at an even position is matched with a neighbour that is no smaller, and no other grouping can do better.

## Questions that lead there

1. Pick four numbers and try all three ways to make two pairs. Which way gives the biggest total?
2. In the winning pairing, what do the pairs look like in value order?
3. If you pair the biggest value with the smallest, what happens to the second pair?
4. Once the numbers are in order, which positions hold the smaller value of each pair?
5. How many values count toward the total, and which positions are they?

## Traps

- **Pairing the two ends.** Ask: "If the biggest value is paired with the smallest, does the biggest value still get wasted?" Let them run `ends-trap`.
- **Pairing in the order given.** Ask: "Does the input order say anything about which values are big?" Let them run `input-order-trap`.
- **Summing the odd positions.** Ask: "In a pair, which value is the one that counts?" Let them run `typical-six`.

## Prerequisites

- Sorting an array and reading it by position.
- The idea of an exchange argument: why swapping a pair never makes the total larger.
