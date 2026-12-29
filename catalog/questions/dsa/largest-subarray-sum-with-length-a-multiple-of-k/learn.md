## Pattern

A running total from the front of the list, and the lowest one seen so far for each leftover of the position after dividing by `k`.

## Key insight

A piece's sum is the running total at its end minus the running total at its start. Its length is a multiple of `k` exactly when the two positions have the same leftover after dividing by `k`. So for each leftover, only the lowest total so far is worth keeping.

## Questions that lead there

1. Show `question`. Which lengths are allowed here? Can you find a piece with a good sum?
2. Keep a running total from the front of 4, -2, -6, 5, 1. What is it after each value, and before the first one?
3. How do you get the sum of 5, 1 from two of those totals?
4. How would you find the best piece with no cleverness? Show `every-piece`, then step through it.
5. How many pieces is that for 200,000 values when `k` is 1?
6. Fix the end at position 5 with `k` equal to 2. Which positions can the piece start from? What do they have in common with 5?
7. Two of those starts have different totals. For the same end, which one gives the larger sum? Can a later end change that?
8. So what is the one number to keep for each leftover? Show `lowest-start`, then step through it.
9. What should be kept before the first value is read, and why?
10. Would one lowest total for all positions do? Show `one-lowest`, then step through it.

## Traps

- **Keeping one lowest total for every position.** Ask: "How long is the piece you just measured?" Let them run `back-to-back`, then step through the picture of the single lowest total.
- **Storing the current total before subtracting.** Ask: "Can a position be paired with itself?" Let them run `two-negatives`.
- **Starting the best sum at 0.** Ask: "What if every allowed piece has a negative sum?" Let them run `example-3`.
- **Forgetting the total before the first value.** Ask: "Which start does a piece from the front use?" Let them run `whole-only`.
- **Keeping totals in 32 bits.** In C++ or Java, ask how low three values of minus a billion can go. Let them run `bottom-limit`.

## Prerequisites

- A running total over a list, also called a prefix sum.
- The remainder of a division, written `position % k` in code. It is the leftover here.
- Keeping a minimum during one pass.
