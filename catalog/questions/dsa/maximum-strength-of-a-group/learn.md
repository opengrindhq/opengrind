## Pattern

Pick a subset that maximizes a product. Decide the sign first, then the size.

## Key insight

Every positive value makes the product larger, so the group keeps all of them. Negative values must come in pairs to keep the product positive. When there is an odd number of negatives, the one to leave out is the one with the smallest size, because it costs the least.

## Questions that lead there

1. If every value is positive, what should the group be?
2. What happens to the sign of a product when you add one more negative value?
3. Two negative values, what sign do they give together?
4. With five negative values, which one would you leave out, and why?
5. What if there are no positive values, only negatives and zeros?
6. What is the answer when the list holds one value, and that value is negative?

## Traps

- **Leaving out the most negative value.** Ask: "Which one costs the most size when it is left out?" Let them run `three-negatives`.
- **Answering 0 for an empty group.** Ask: "Must the group be non-empty? What is the strength of a single -5?" Let them run `lone-negative`.

## Prerequisites

- Products of several numbers, and how the sign of a product depends on negative factors.
- Sorting a list, and choosing the element closest to a value.
