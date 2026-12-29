## Pattern

Split into groups that can never mix, then sort and pair in order inside each group. The best pairing gives a total, and one operation removes a fixed amount of it.

## Key insight

An operation moves a value by 2, so odd stays odd and even stays even. Inside each group, pairing smallest with smallest gives the smallest total gap. Every operation can close 4 of that total, so the answer is the total divided by 4.

## Questions that lead there

1. Show `question`. If we already knew which value must become which, how would you count the operations?
2. How much closer to their targets can one operation bring two values, added together?
3. So what do we want from the pairing? Which total should be small?
4. Try the simplest pairing: sort both lists and match by position. Show `mixed`, then step through it. What is wrong with the second column?
5. Which values can a 1 ever turn into? What does that do to the two lists?
6. Now look at the odd values only. 5 and 9 must become 1 and 7. Show `crossing`, first stage. What happens where the two walks meet?
7. Suppose they swap targets there. Does the total change? Show the second stage. Which walk now wastes steps? Step to the end of `crossing`. What does undoing a crossing do to the total?
8. So who should be paired with the smallest value? Show `in-order`, then step through it, asking for each pair before it appears.
9. The total gap is 12. Why can't two operations be enough?
10. Could we get stuck, with only values that are too low? Think about the sum of the list. Show `closing`, then step through it.
11. What would change if an operation moved the values by 3 instead of 2?

## Traps

- **Sorting everything together.** An odd value gets paired with an even one. Ask: "Can a 1 ever become a 2?" Let them run `parity-trap`: the result is 0, but the answer is 1.
- **Pairing in the order given.** Splitting by odd and even is right, but each group still has to be sorted. Let them run `falling-same`: the result is 6, but nothing needs to change.
- **Dividing each gap by 4.** Gaps of 2 are rounded down to 0 and lost. Let them run `example-1`: the result is 2, not 3. Add all the gaps first.
- **Dividing by 2.** One operation moves two values, so it closes 4 and not 2. Let them run `example-1`: the result is 6, not 3.
- **A 32-bit total.** In C++ or Java, ask how large the total gap can get. It can be about 50 billion. No test here reaches that size, so they have to spot it.

## Prerequisites

- Sorting a list, and testing for odd and even with a remainder.
- Absolute difference as a distance.
- Saying why a swap never makes an answer worse.
