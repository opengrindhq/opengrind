## Pattern

Greedy by difference: start from the smallest sum, count how many changes are needed, then make the cheapest ones.

## Key insight

Round every price down. Each price that goes up instead adds exactly 1 to the sum, so the number of ups is fixed. Going up costs 1000 thousandths minus what is left over, so the prices with the most left over are the cheapest to send up.

## Questions that lead there

1. Show `question`. How many choices does each price have? What ties the choices together?
2. How would you find the smallest total error with no cleverness at all? How many mixes is that for 30 prices?
3. What is the smallest sum you can make? Show `all-down`, then step through it.
4. By how much does the sum change when one price goes up instead of down? So how many must go up?
5. When can no choice work? Show `out-of-reach`, then step through it. What would a target that is too high look like?
6. A price has 900 thousandths left over. What does going down cost, and what does going up cost?
7. So which prices would you send up first? Show `cheapest-up`, then step through it.
8. The last step there makes the total error grow. Why do it?
9. What if you start with the least left over? Show `smallest-first`, then step through it. Where does the extra error come from?
10. Swap a price you sent up for one you left down. Can the total error go down?

## Traps

- **Sending up the smallest amount left over.** Ask how far that price is from the next whole number. Let them run `trap-ascending`.
- **Rounding each price to its nearest whole number.** Ask what the rounded values add up to. Let them run `example-4`, where one price must go the longer way.
- **Counting a whole price as one that can go up.** Ask what 1.000 rounds up to. Let them run `whole-prices-short`.
- **Losing a zero after the point.** Ask how 1050 thousandths is written as a price. Let them run `unsorted-mix`.

## Prerequisites

- Sorting a list of numbers.
- Whole-number division and remainder, to split a price into its whole part and what is left over.
