## Pattern

Dynamic programming over subsets: one bit per number, and one yes or no for each subset.

## Key insight

Lay the groups out in one line. What the open group holds is the sum so far, modulo the target, so it depends only on which numbers are used, not on their order. Each subset is decided once.

## Questions that lead there

1. Show `question`. What must each group add up to? When can you say no straight away?
2. A number fits in two groups. How would you know which one to choose? What if you guess wrong?
3. Show `backtrack`, then step through it. Which early choice caused the dead end, and when did the search find out?
4. Two groups hold the same sum. Is it worth trying a number in both?
5. Show `line-up` one part at a time. Suppose a split works, and its groups are laid end to end. When is a group full? What does the open group hold?
6. If the same numbers were placed in another order, what would the open group hold?
7. So how many different situations are there for 16 numbers?
8. Show `subsets`, then step through it. Before each step, ask which numbers fit next, and which rows that marks.
9. Why is every row finished by the time we get to it?
10. Show `stuck`. The total divides evenly. Which rows are never marked, and why?

## Traps

- **Checking only the total.** Ask whether a total that divides by k always splits. Let them run `divisible-trap`.
- **Giving each number to the emptiest group.** Ask whether that choice always leaves room for the last numbers. Let them run `lpt-trap`.
- **Forgetting a single big number.** Ask what a number bigger than the target does. Let them run `too-big-item`.
- **Leaving out the room check.** Ask what happens if a number spills over into the next group. Let them run `divisible-trap` again: every subset would be marked, and the answer would be a wrong yes.

## Prerequisites

- Recursion that undoes a choice when it fails.
- Bitmasks: a set of up to 16 items stored in one integer.
- Remainders: what is left after dividing by the target.
