## Pattern

A greedy scan: read from the left, look at one pair of neighbours at a time, and take the first swap that helps.

## Key insight

All the strings have the same length, so the first place where two differ decides. A swap leaves everything before its pair alone. So the first allowed swap that brings a smaller digit forward beats every later one, which keeps the larger digit in that place.

## Questions that lead there

1. Show `question`. Which pairs of neighbours may be swapped?
2. Two strings have the same length. How do you tell which one is smaller?
3. Show `every-swap`, then step through it. At which place is each comparison decided?
4. In the last step, swapping 8 and 6 did make the original string smaller. Why did it still lose?
5. Look at just the two digits of a pair. When does swapping them make the string smaller?
6. Do you need to build the whole string to know that? Show `first-drop`, then step through it.
7. At the step where the scan stops, why can no later pair do better? Why can't an earlier one?
8. Now try `1000`. Is any pair worth swapping, and what do you return?
9. How many pairs does the scan read, and how much work did trying every swap take?

## Traps

- **Forgetting the odd and even rule.** Ask: "May the 7 and the 2 be swapped?" Let them run `mixed-parity-drop`.
- **Carrying on after the swap.** Ask: "How many swaps did your loop make?" Let them run `odd-run-down`.
- **Looking for the largest drop.** Ask: "Which digit of the answer does each swap change first?" Let them run `small-drop-first`.
- **Swapping without checking the order.** Ask: "What does swapping 1 and 3 do to 13579?" Let them run `ascending`.

## Prerequisites

- Comparing two strings of the same length, one character at a time.
- Telling odd digits from even ones with a remainder.
- Scanning a string once and stopping early.
