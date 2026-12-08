## Pattern

Search over the subsets of the numbers, one bit per number, and remember which subsets can be reached.

## Key insight

If the numbers can be split into groups of equal sum, you can line them up one group after another. Walk along that line keeping a running total, and each time the total reaches a multiple of the target, a group has closed. So the question becomes: is there an order of the numbers where the running total never jumps over a multiple of the target? Whether a subset can be lined up that way depends only on which numbers it holds, so each subset needs to be checked once.

## Questions that lead there

1. What is the target sum for each group, and what does a total that does not divide by k tell you?
2. Why is a number bigger than the target an immediate no?
3. How many subsets are there of 16 numbers, and can you check each one a bounded amount of work?
4. For a subset, what does the running total modulo the target tell you about the group that is open?
5. When can a number be added to a subset without a group overflowing?

## Traps

- **Checking only the total.** Ask whether a total that divides by k always splits. Let them run `divisible-trap`.
- **Giving each number to the emptiest group.** Ask whether that greedy choice always leaves room for the last numbers. Let them run `lpt-trap`.
- **Forgetting a single big number.** Ask what a number bigger than the target does. Let them run `too-big-item`.

## Prerequisites

- Bit masks: a set of up to 16 items stored in one integer.
- Simple modular arithmetic on running totals.
