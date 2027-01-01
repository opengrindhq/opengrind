## Pattern

Sort, then stop early: once one partner is too large, every later one is too.

## Key insight

For the smaller number `x` of a pair, a gap of at most `x` means the larger number is at most `2x`. In sorted order, the first number past `2x` ends the search for `x`.

## Questions that lead there

1. Show `question`. Which two things does a pair need to be the answer?
2. What does an XOR keep? Show `xor-digits`, and ask for each digit before you reveal the XOR.
3. Can you tell which pair has the largest XOR without working it out?
4. So what is the plainest way to be sure? Show `every-pair`, then step through it.
5. Stop at 2 and 6. Their XOR beats the best so far. Why doesn't it count?
6. Look at the finished grid. Which tests did we do twice?
7. Take 3 as the smaller number. How large can a close partner be? Show `reach`, one stage at a time.
8. If the numbers are in order, what do you know after the first one past the double? Show `stop-at-double`, then step through it.
9. What if nearly all the numbers are between 50 and 100? How many pairs does the stop save then?

## Traps

- **Trying only neighbours in sorted order.** Ask: "Could a number further along still be close?" Let them run `neighbour-trap`.
- **Stopping early without sorting.** Ask what makes it safe to skip the later numbers. Let them run `top-of-range`.
- **Stopping at the double itself.** Ask whether 3 and 6 are close. Let them run `doubling-powers`.
- **Comparing the gap with the larger number.** Ask which of the two the rule names. Let them run `two-far-apart`.

## Prerequisites

- Two nested loops over an array.
- Binary digits, and what XOR does to two of them.
- Sorting an array.
