## Pattern

Pick the best combination from a list whose sign matters. The best answer comes from a few known places in the sorted order.

## Key insight

Two negative values multiply to a positive one. So a winning triple is either the three largest values, or two very negative values with the largest value. Only five values can ever matter.

## Questions that lead there

1. How many triples are there for 10,000 values? Is checking them all practical?
2. What is the sign of a product of two negatives?
3. When could three large positives lose to a pair of negatives and a positive?
4. Which values, once the list is in order, could possibly sit in a winning triple?
5. How many values do you need to remember as you scan the list once?

## Traps

- **Taking the three largest.** Ask what two very negative values multiply to. Let them run `negatives-trap`.
- **Ignoring the signs.** Ask whether the biggest size always gives the biggest product. Let them run `one-big-negative`.
- **Forgetting the all-positive case.** Ask what happens when every value is positive. Let them run `all-positive-trap`.

## Prerequisites

- Sorting a list and reading its ends.
- Reasoning about the sign of a product.
