## Pattern

Walk right through the list once, and let each value update what you know about the runs that end at it.

## Key insight

A product's sign depends only on how many of its values are negative. So each run ending here is either positive or negative, and you can track the longest of each. A new value keeps or flips the two lengths, and a zero ends them both.

## Questions that lead there

1. Take one run that ends at the fifth value. What decides whether its product is positive?
2. What does a zero do to every run that includes it?
3. You know the longest positive and the longest negative run ending at the previous value. What happens to them when the next value is positive?
4. What happens when the next value is negative?
5. Could you get the answer from only one of those two lengths?

## Traps

- **Ignoring the signs.** Ask: "What is the product of a list holding only -7?" Let them run `single-negative`.
- **Dropping one value.** Ask: "Where does the negative sit in the run?" Let them run `one-negative-in-middle`.
- **Forgetting the reset at zero.** Ask: "Does a run that crosses a zero still have a product?" Let them run `zero-splits`.

## Prerequisites

- Looping over an array while keeping a few variables up to date.
- Knowing that a product is positive when its count of negative factors is even.
