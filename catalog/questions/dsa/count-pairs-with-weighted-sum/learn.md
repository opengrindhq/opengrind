## Pattern

Pairs of positions tied by a sum. Fix the later position, work out what the earlier one must supply, and look up how many earlier positions supply it. The counts sit in a hash map.

## Key insight

Once the later position is fixed, the earlier one must have one exact product, value × x. So a count of each earlier product is enough, and the positions themselves aren't needed. Look first, then record, so a position never pairs with itself.

## Questions that lead there

1. Show `question`. Take positions 0 and 1. What does each value add to the sum? What if the two values swapped places?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many cells does one step settle? How many cells are there for 100,000 values?
4. Stop at one later position. Which part of the sum is already fixed? What must the earlier position supply?
5. Can two different products both be right for the same later position?
6. So walking from left to right, what do you need to remember about the positions behind you? Show `count-products`, then step through it.
7. Why can a whole column be crossed out after one look?
8. What if several earlier positions have the needed product? Show `repeats`, then step through it.
9. Should a position record its product before or after it looks? Why?
10. What if a position recorded its plain value instead of its product? Show `raw-value`, then step through it.

## Traps

- **Recording the plain value.** Ask: "What does the earlier value add to the sum when x is 2?" Let them run `coefficient-trap`.
- **Recording before looking.** Ask: "At the very first position, what should the look find?" Let them run `many-answers`.
- **Swapping x and y.** Ask: "Which of the two positions goes with y?" Let them run `order-matters`.
- **A 32-bit answer.** Ask: "How many pairs do 100,000 equal values make?" In C++ or Java, let them run `full-row`.

## Prerequisites

- Walking through a list once, from left to right.
- Moving a term from one side of an equation to the other.
- Counting how often each number appears with a hash map.
