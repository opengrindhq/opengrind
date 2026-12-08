## Pattern

One pass over the list, keeping running values that hold the best partial result so far.

## Key insight

The last factor is the only one that is not a difference, so each position can be scored as k once you know the best pair of earlier numbers. That best pair can be kept as you go. At each position, score it as k first, then fold it in as a possible middle value, and then as a possible first value.

## Questions that lead there

1. How many triplets are there for 100,000 numbers?
2. For a fixed middle position j, which first position i gives the biggest difference?
3. For a fixed k, what do you need to know about the numbers before it?
4. How can you keep that information as you walk the list?
5. When you reach a new number, what should you do with it first?

## Traps

- **Pairing only neighbours.** Ask: "Must the middle number sit right before the last one?" Let them run `adjacent-trap`.
- **Forgetting the floor at zero.** Ask: "What should the answer be when every triplet is negative?" Let them run `all-negative`.

## Prerequisites

- A single pass over a list with running values.
- Reading an ordering condition on indices (i before j before k).
