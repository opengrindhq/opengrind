## Pattern

Greedy: take the smallest numbers that can't clash, then add them up with a formula instead of a loop.

## Key insight

Below the target, every number has one partner that makes the target with it. Each pair can give only one number, so take the smaller one. That leaves 1 up to half of the target, then the target and everything above it.

## Questions that lead there

1. Show `question`. If there were no target to avoid, which five numbers would you take?
2. The target is 6 and you have taken 1. Which number can you no longer take?
3. Show `walk`, then step through it. Before each step, ask whether the number can be kept.
4. Why can 3 stay, when 3 + 3 is 6?
5. Two numbers were skipped. Could swapping one in ever lower the sum?
6. What if `n` is a billion? How many steps does the walk take?
7. Show `take-pairs` at its start. How many numbers can one column give, and which one is cheaper?
8. How many smaller numbers are there for any target? Step once and check.
9. We still need more. Which numbers have no partner at all? Step again.
10. How would you add 1 to `low` without a loop? Then step through the sums.
11. The target is 4 and `n` is 2. Is 2 allowed? Show `half-left-out`, then step through it.
12. What if we need fewer numbers than there are columns? Show `few-entries`, then step through it.

## Traps

- **Leaving out the middle number.** Ask: "How many times can 2 be in the array?" Let them run `even-target-half`.
- **Always taking all the small numbers, even when n is smaller.** Ask how many entries the array may have. Let them run `hundred-below-target`.
- **Continuing from the target plus 1.** Ask what 6 would need to make 6. Let them run `one-past-half`.
- **Sums that don't fit.** In C++ or Java, 32-bit integers overflow. Ask how big the sum gets when both inputs are a billion. Let them run `max-both-large`.

## Prerequisites

- The sum of the numbers from 1 to k.
- Integer division, and the remainder after dividing (modulo).
- Saying why a greedy choice is safe, at least informally.
