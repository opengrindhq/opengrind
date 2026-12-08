## Pattern

Pair counting with a lookup table. For each item, count the earlier items that complete a target, and remember how many of each kind you have seen.

## Key insight

A good meal's sum is one of 22 powers of two, since scores are at most 2^20. So each dish has only 22 possible partner scores, and each one can be looked up in a table of the scores seen so far. Keep a count per score, not just a yes or no, because repeated scores make several different meals.

## Questions that lead there

1. For 100,000 dishes, how many pairs are there to check one by one?
2. What is the largest sum two scores can make? Which powers of two could a sum equal?
3. For one dish and one power of two, what score must its partner have?
4. Why should the dish be checked against the table before it is added to it?
5. If three dishes share a score, how many earlier dishes can the third one pair with?
6. What should the table store, so that repeated scores are counted correctly?

## Traps

- **Counting each score once.** Ask: "If three dishes share a score, how many earlier dishes can the third one pair with?" Let them run `triple-twins`.
- **Stopping the powers at 2^20.** Ask: "What is the largest sum two scores can make?" Let them run `power-limit-pair`.

## Prerequisites

- Hash maps that count keys.
- Powers of two, and that a power of two has one bit set.
- Counting each pair of positions once.
