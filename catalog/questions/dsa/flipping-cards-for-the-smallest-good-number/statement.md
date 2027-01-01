You are given two lists of whole numbers, `fronts` and `backs`, both of length `n`. Card `i` has `fronts[i]` printed on its front and `backs[i]` printed on its back. At the start, every card lies front side up.

<figure data-figure="question"></figure>

You may flip any cards, as many as you like, including none.

After the flips, a number is good when it faces down on at least one card and faces up on no card. The same number can be on several cards.

Return the smallest number that can be made good. If no number can be, return 0.

## Constraints

- `n == fronts.length == backs.length`
- `1 <= n <= 1000`
- `1 <= fronts[i], backs[i] <= 2000`
