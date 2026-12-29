## Pattern

Prefix sums, with one variable for each list, and a target worked out before the walk.

## Key insight

Two equal parts of a list are each half of its total. So a split is fair exactly when both lists have the same total and both left sums equal half of it.

## Questions that lead there

1. Show `question`. How many sums does one cut make, and which of them must agree?
2. How would you test one cut with no cleverness at all? Show `every-split`, then step through it.
3. Look at two neighbouring rows of its grid. How many numbers changed sides?
4. What do the left and right parts of `a` always add up to? If they are equal, how large is each?
5. What does that say about the totals of `a` and `b`? What if the total is odd?
6. If both left sums are at the half, do you still need to add up the right parts?
7. How do you get the next left sum from this one? Show `carry-sums`, then step through it.
8. A left sum has gone past the half. Can you stop? Show `both-at-half`, then step through it.
9. What if you never compare the two totals? Show `never-compared`.

## Traps

- **Giving each list its own half.** Ask: "Each list splits evenly. Are all four parts equal?" Let them run `halves-differ`.
- **Comparing the left sums only with each other.** Ask what the right parts are at the first cut. Let them run `equal-sevens`.
- **Forgetting that the total can be odd.** Rounding the half down makes a wrong match. Let them run `odd-total`.
- **Letting the cut come after the last number.** Ask what the right parts hold then. Let them run `two-zeros`.
- **Stopping once a left sum passes the half.** Ask what a negative number does next. Let them run `example-4`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a sum in a variable while a loop runs.
