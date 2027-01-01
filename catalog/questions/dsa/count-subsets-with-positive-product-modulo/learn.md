## Pattern

Counting combinations: split the values into groups that behave alike, then multiply and add the ways to choose from each group.

## Key insight

A product is positive when it has no zero and an even number of negatives. So the list shrinks to two counts, and each even split adds C(neg, j) × C(pos, k - j).

## Questions that lead there

1. Show `question`. Which selections count here, and which don't?
2. How would you visit every selection once, and never the same one in another order? Show `every-selection`, then step through it.
3. What did each call need to know about the values picked so far?
4. How many selections are there with 60 values and 30 picks?
5. If you swap a 5 for a 6, does any answer change? What about a zero? Show `signs`, then step through it.
6. Take two negatives and two positives. Can the product ever be negative? Show `pairs` at its first stage: how many selections use this one pair of negatives?
7. Now show the whole grid. Why do we multiply 6 by 3?
8. What about three negatives and one positive? So which numbers of negatives are worth trying? Show `splits`, then step through it.
9. What should the count be when a row needs more positives than there are?
10. C(a, b) has a division in it. Why can't we divide a remainder? Show `undo`, then step through it.

## Traps

- **Counting a zero as positive.** Ask what the product is once a zero is picked. Let them run `zero-not-positive-trap`.
- **Adding every number of negatives.** Ask for the sign of one negative and three positives. Let them run `negatives-odd-pick`.
- **Choosing all k from the positives.** After j negatives, only k - j picks are left. Let them run `balanced-mix`.
- **Not handling "choose more than there are".** That is 0 ways, not a lookup outside the list. Let them run `too-few-positives`.
- **Dividing remainders.** It passes the small tests, because nothing there passes the modulus. Let them run `mixed-large`.

## Prerequisites

- What "n choose k" counts, and its formula with factorials.
- Remainders: adding and multiplying modulo a number.
- Fast powers by repeated squaring.
