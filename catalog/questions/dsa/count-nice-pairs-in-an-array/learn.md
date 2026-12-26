## Pattern

Pairs of positions tied by an equation. Rearrange it until each side is about one position only, then count equal values with a hash map.

## Key insight

Take both reversals away from both sides of the condition. Each side is then one number's difference from its own reversal. So a pair is nice exactly when the two differences are equal, and group sizes give the count.

## Questions that lead there

1. Show `question`. Pick two of the numbers. How would you check whether they are nice together?
2. How would you count the nice pairs with no cleverness at all? Show `test-pairs`, then step through it.
3. How many cells does one test settle? How many cells are there for 100,000 numbers?
4. Write down the condition. Which terms are about `i`, and which are about `j`?
5. Can you move the terms so that each side is about one position only? What is left on each side?
6. So what one value would you work out for each number? Show `one-key`, then step through it.
7. Compare its green cells with the ones from testing every pair. Why are they the same?
8. Three numbers share a difference. How many nice pairs do they make? What about a group of one?
9. So what do you need to know about each group? Show `group-pairs`, then step through it.

## Traps

- **Adding the reversal instead of subtracting it.** Ask: "Which sign does each reversal have once it has moved?" Let them run `sum-key-trap`.
- **Dropping the sign of the difference.** Ask: "Are 13 and 31 nice together? Check both sums." Let them run `example-3`.
- **Counting each pair twice.** Ask: "Two equal numbers: how many pairs with the earlier position first?" Let them run `two-equal`.
- **Forgetting the modulo.** Ask: "How many pairs do a hundred thousand equal numbers make?" Let them run `all-same-large`.

## Prerequisites

- Reversing the digits of a number.
- Moving terms from one side of an equation to the other.
- Counting how often each value appears with a hash map.
