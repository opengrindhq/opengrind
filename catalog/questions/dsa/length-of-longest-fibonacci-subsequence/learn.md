## Pattern

Dynamic programming over pairs: the length of the chain that ends with a pair is one more than the length for the pair before it.

## Key insight

The last two values of a chain fix the one before them: it is the last value minus the one before last. So a pair can extend only one earlier pair, and if that pair's length is kept, no walk is needed.

## Questions that lead there

1. Show `question`. If a chain starts with 3 and 4, what must come next, and after that?
2. How would you find the longest chain with no cleverness at all? Show `every-pair`, then step through it.
3. Stop at the pair 4 and 7. Which chain had already passed through these values?
4. How many pairs do 1000 values make, and how far can each walk look?
5. Now stand at the end. Show `look-back` up to the last two values. Which value came just before 7 and 11?
6. How many places in the list can hold that value? Show the rest of `look-back`.
7. If you knew the length of the chain ending in 4 and 7, what is it for 7 and 11?
8. What could go wrong when you look for the earlier value? Show `chain-ends`, then step through it, and pause at the first orange value.
9. Why is the earlier pair's box always filled before you read it?
10. When every box says 2, what do you return?

## Traps

- **A pair is already a chain.** Ask: "Does a pair with nothing before it make an answer?" Let them run `no-chain-two`.
- **Neighbours only.** Ask: "Must the values of a chain sit next to each other?" Let them run `skip-a-value`.
- **Taking the needed value from anywhere.** Ask: "The pair is 2 and 4, so you need a 2. Is there one before the pair?" Let them run `three-stray`.

## Prerequisites

- Arrays, and a hash map from a value to its position.
- Filling a grid in an order where the boxes you read are ready.
