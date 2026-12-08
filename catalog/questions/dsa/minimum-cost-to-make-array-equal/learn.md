## Pattern

Choosing one target that every position moves to, where each position's cost is its price times its distance from the target.

## Key insight

Moving the target one step changes the total by the prices on one side and the prices on the other. So the best target is the balance point, where half the price lies on each side. Sorting by value finds it.

## Questions that lead there

1. For one target, how would you compute the total cost?
2. If the target moves one step, which positions cost more and which cost less?
3. Which values could be the best target? Must it be one of the values already in the list?
4. Think of each price as a weight on its value. Where would the weights balance?
5. After sorting by value, how would you find that balance point in one pass?

## Traps

- **Using the middle value by count.** Ask: "Does a costly position pull the target towards itself?" Let them run `heavy-far-end`.
- **Moving to the most expensive position.** Ask whether the cheap positions next to it cost more together. Let them run `heavy-start`.
- **Rounding half down.** With prices totalling an odd number, half is not a whole number. Ask when the running total really reaches half. Let them run `odd-total-split`.
- **Overflow.** Ask how large the answer can get when the values climb one by one. Let them run `rising-line`.

## Prerequisites

- Sorting pairs of values.
- Absolute distance, and sums of distances.
- Why the cost of a target has a lowest point, at least informally: each term is a price times a distance.
