## Pattern

A product is maximised by a sum of equal-ish pieces, and the best piece size is found by trying small cases.

## Key insight

Pieces of size 1 add nothing to a product. A piece of 4 or more can be split into smaller pieces with a product at least as big. Of the sizes left, a piece of 3 gives the most product per unit of sum, so it is the one to use as often as possible.

## Questions that lead there

1. Try a few splits of 6 by hand. Which one wins?
2. Does a piece of size 1 ever help? Why not?
3. Is 4 worth keeping whole, or can you split it into 2 and 2 with a bigger product?
4. Compare 6 as 3 and 3 against 2, 2 and 2. What changes as the number grows?
5. So which piece should you take off again and again?
6. What do you do with the last few units?

## Traps

- **Splitting into halves.** Ask how the answer changes if three pieces are allowed. Let them run `eleven-breaks-halves`.
- **Taking off twos.** Ask whether two threes beat three twos for the same sum. Let them run `nine-breaks-all-twos`.
- **Forgetting that a split is forced.** Ask what the rule says for a number that must be split into at least two pieces. Let them run `three-is-smallest-split`.

## Prerequisites

- Integer division and remainders.
- Comparing products of a few small numbers by hand.
