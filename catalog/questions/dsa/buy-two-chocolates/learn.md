## Pattern

Keep only what you need from a single pass, and let the rest go.

## Key insight

The cheapest pair is made of the two smallest prices. You never need to compare every pair. While scanning, a running smallest and second smallest are enough.

## Questions that lead there

1. How many pairs of different chocolates are there in a list of n prices?
2. If you wanted the cheapest pair, which prices could possibly be in it?
3. As you read each price, what do you need to remember about the ones before it?
4. When a new price arrives, which of your remembered values can it replace?
5. Does the order of the list affect which two prices are the cheapest?

## Traps

- **Trusting the list order.** Ask: "Does the first pair of prices have to be the cheapest?" Let them run `first-pair-trap`.
- **Buying one chocolate twice.** Ask: "Are you allowed to buy the same chocolate twice?" Let them run `same-item-twice`.
- **Forgetting the no-fit case.** Ask: "What should you return when no pair is affordable?" Let them run `two-too-dear`.

## Prerequisites

- Lists and a single loop over them.
- Comparing values and keeping a running best.
