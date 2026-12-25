## Pattern

One target for every value, where each position pays its price times its distance. The best target is the weighted median: sort by value, then add up prices until they reach half.

## Key insight

Moving the target up by one adds the prices at or below it and removes the prices above it. So climb while the prices above are larger, and stop at the first value where they are not.

## Questions that lead there

1. Show `question`. If every value moves to 4, what does each position pay?
2. How would you find the best target with no cleverness? Show `every-value`, then step through it.
3. Must the target be a number already in the list? What happens to the total as the target crosses the gap between two neighbouring values?
4. Look at the totals. What shape do they make? How much work is it to get them all for 100,000 values?
5. Stand at one target and move it up by one. Which positions pay more, and by how much? Which pay less?
6. So what two sums tell you whether to keep climbing? Show `weigh` at its start, then step through it.
7. After the stop, why can the total never get smaller again higher up?
8. What must you do to the lists first, so that one pass can keep both sums?
9. The target is known. How do you get the answer? Show `pay`, then step through it.

## Traps

- **Using the middle value by count.** Ask: "Does a high price pull the target towards itself?" Let them run `heavy-far-end`.
- **Moving to the most expensive position.** Ask what the other positions pay together. Let them run `heavy-start`.
- **Rounding half down.** The prices may add up to an odd number. Ask when the running sum really reaches half. Let them run `odd-total-split`.
- **A 32-bit total.** Ask how large the answer gets when the values climb one by one at the top price. Let them run `rising-line`.

## Prerequisites

- Sorting pairs by their first item.
- A running sum over a list.
- Distance as an absolute difference.
