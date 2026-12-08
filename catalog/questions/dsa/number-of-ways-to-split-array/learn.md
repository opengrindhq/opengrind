## Pattern

One pass that keeps a running sum, where the other side of every cut is found by subtraction from a total that is known in advance.

## Key insight

The right side of a cut is the whole total minus the left side. So a cut can be judged from the running sum alone, with no need to add up the right side again.

## Questions that lead there

1. How many cuts are there, and how much work does re-adding both sides cost for each?
2. Which numbers change from one cut to the next?
3. If you know the total in advance, what is the right side in terms of the left side?
4. Which comparison decides a cut, and what does the statement say about equal sides?
5. Is the last position a real cut? What is its right side?

## Traps

- **Strict or not.** Ask what the statement says about equal sums. Let them run `equal-split-trap`.
- **Counting the last position.** Ask what the right side is after the last number. Let them run `pair-unequal`.
- **Stopping one cut short.** Ask which is the last real cut, and whether the loop reaches it. Let them run `zeros-pair`.
- **Overflow in the total.** Each number is small, but a hundred thousand of them can add up to about 10 billion. Ask which type holds that. Let them run `all-max`.

## Prerequisites

- Running sums, and how to update one as you walk a list.
- Simple algebra with an inequality, to turn two sides into one.
