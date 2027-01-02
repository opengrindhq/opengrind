## Pattern

Binary search on the answer: pick a count, work out what it costs, and settle every count on one side of it.

## Key insight

More alloys never cost less. So on one machine the counts split once, into those that fit the budget and those that don't, and one price in the middle settles a whole side.

## Questions that lead there

1. Show `question`. What does one alloy use on machine 0, and what is in stock?
2. What would 3 alloys on machine 0 cost? Let them work it out, then show `one-count`, one stage at a time.
3. Metal 1 has a unit to spare there. What does that do to the cost?
4. With no cleverness at all, how would you find the most one machine can make? Show `count-each`, then step through it.
5. Why is it safe to stop a machine at the first count that costs too much?
6. How many counts could that be, with a stock and a budget of 100 million each?
7. What do the costs look like across all the counts? Show `one-split`, one stage at a time.
8. You price one count and it fits. Which counts are settled? What if it costs too much?
9. Which count always fits? Which count is sure to cost too much, and why?
10. Which count should you price first? Show `halve-counts`, then step through it.
11. When do you stop, and which of `low` and `high` is the machine's answer?
12. Why does each machine get its own search?

## Traps

- **Counting spare stock as a refund.** Ask: "Can the workshop sell what it doesn't use?" Let them run `stock-covers-metal`.
- **Forgetting the stock.** Ask what 10 alloys cost when the stock covers them all. Let them run `stock-only`.
- **Starting high too low.** Ask: "Can you make more alloys than the largest stock?" Let them run `rising-prices`, where a limit set from the stock alone stops too early.
- **Returning the last machine's count.** Ask which machine wins. Let them run `middle-machine-wins`.
- **A cost held in 32 bits.** Ask how many units 50 million alloys need at 100 units each. Let them run `value-limits-stock` in C++ or Java.

## Prerequisites

- Arrays and a pass over them.
- Binary search on a sorted list.
