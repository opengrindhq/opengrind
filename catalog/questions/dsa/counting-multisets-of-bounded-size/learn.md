## Pattern

Counting choices where repeats are allowed and order doesn't matter. Turn each choice into a line of items and dividers, then count the lines.

## Key insight

Lay out exactly `k` items and let the ones after the last divider be unbought. Then every purchase is one line of `k` items and `n` dividers. There are C(n + k, k) lines, and one of them buys nothing.

## Questions that lead there

1. Show `question`. Is picking A then B a different purchase from B then A?
2. Look only at the last kind. Which two groups do the purchases fall into?
3. After you buy one of that kind, which kinds can you still buy, and how many more items?
4. What should a box hold when there are no kinds, or no items allowed? Show `grow`, then step through it.
5. Why is the answer one less than the last box?
6. If you always lay out all `k` items, where do the unbought ones go? Show `as-lines` at its first stage.
7. Can two purchases share a line? Can one purchase have two lines? Show the next stage.
8. Which line must not count? Show the last stage.
9. With `n` dividers down, how many places can the first item go? And the second? Show `count-lines`, then step through it.
10. Why do we divide, and by what?
11. Once the products are reduced, why can't we just divide? What can we multiply by instead?

## Traps

- **Counting orders of picking.** Multiplying n choices for each item counts A then B twice. It returns 6 on `two-kinds-two`, where the answer is 5.
- **Going to the row above after buying one.** Then no kind can be bought twice. It returns 3 on `two-kinds-two`.
- **One divider too few.** With n - 1 dividers, every item must be bought. Even after taking one away, it returns 9 on `three-kinds-three`, where the answer is 19.
- **Keeping the empty purchase.** It returns 20 on `three-kinds-three`.
- **Dividing the reduced products.** Plain whole-number division returns 4 on `modulus-missed`. Ask what the two products were before they were reduced.

## Prerequisites

- Filling a grid of counts from smaller counts.
- Factorials and binomial coefficients.
- Remainders, and raising a number to a power by repeated squaring.
