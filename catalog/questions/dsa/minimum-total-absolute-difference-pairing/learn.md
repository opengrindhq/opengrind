## Pattern

Pairing two lists one to one to minimise a total cost, where matching in order is the answer.

## Key insight

If a smaller value on one side faces a bigger value on the other, swapping their partners never costs more. So an optimal pairing never crosses, and matching in sorted order is best.

## Questions that lead there

1. How many ways can you pair the values? What does checking them all cost?
2. For two values on each side, which pairing is cheapest, and why?
3. What happens to the cost when two pairs cross, with the smaller on one side facing the bigger on the other?
4. If you swap their partners, can the total go up?
5. So what does a best pairing look like, once you know the order of each list?

## Traps

- **Pairing in the order given.** Ask whether the input order says anything about which costs are small. Let them run `zip-trap`.
- **Always taking the nearest partner.** Ask what that partner costs the value that comes later. Let them run `greedy-trap`.
- **Equal values.** When many values are the same, does the pairing still matter? Let them run `all-equal`.
- **Large sums.** Could the total outgrow a 32-bit integer? Let them run `value-limits`.

## Prerequisites

- Sorting a list and reading it in order.
- Saying why a swap argument is safe, at least informally.
