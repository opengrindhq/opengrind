## Pattern

Prefix sums with a hash map: add the list up once, then turn "does this removal work?" into a lookup of one running total on each side of the removed value.

## Key insight

Take out `x`, and each part must sum to half of what remains. A cut before `x` has running total `half`. A cut after `x` still counts `x`, so its running total is `half + x`.

## Questions that lead there

1. Show `question`. Which two choices are you making?
2. How would you try every choice? Show `every-choice`, then step through it.
3. What work does each new row repeat? How much is that for 100,000 values?
4. If you take out `x`, what must each part sum to? What if that sum can't be halved?
5. Now add the list up once, with nothing taken out. If the cut comes after `x`, what does the running total there read? Show `two-sides` up to the first cut.
6. And if the cut comes before `x`? Show the second cut.
7. So which two totals do you look for, and on which side of `x`?
8. Two cuts can share a running total. For a cut after `x`, which would you keep? And for a cut before it?
9. Show `two-lookups`, then step through it. What does one step rule out?
10. What goes wrong if you keep only the first cut? Show `only-first-cut`.

## Traps

- **Forgetting that the running total counts the removed value.** Looking for half on both sides misses every cut after the removed value. Let them run `remove-first`.
- **Ignoring the side.** A cut with the right total on the wrong side of the removed value is no answer. Let them run `example-3`.
- **Keeping one cut per total.** The first cut may lie before the removed value while a later one works. Let them run `example-4`.
- **Letting a part be empty.** Let them run `empty-side-trap` for the first part and `empty-tail-trap` for the second.
- **Halving an odd sum.** Integer division drops the remainder and finds a split that isn't equal. Let them run `all-ones`.

## Prerequisites

- Running totals of a list, in one pass.
- A hash map from a value to a position.
