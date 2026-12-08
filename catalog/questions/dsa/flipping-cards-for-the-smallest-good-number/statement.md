You are given two lists of whole numbers, `fronts` and `backs`, both of length `n`. Card `i` has `fronts[i]` printed on its front and `backs[i]` printed on its back. At the start, every card lies front side up.

You may flip any cards, as many as you like, including none.

A number is good when it faces down on at least one card and faces up on no card.

Return the smallest number that can be good after the flips. If no number can be good, return 0.

## Constraints

- `n == fronts.length == backs.length`
- `1 <= n <= 1000`
- `1 <= fronts[i], backs[i] <= 2000`
