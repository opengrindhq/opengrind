## Pattern

Running totals from the start of the list, with a count of how often each total has come up.

## Key insight

A piece sums to k exactly when the running total now is k more than the running total just before the piece began. So each position asks how many earlier running totals were exactly the current total minus k. Counts, not yes or no, because repeated totals each give their own piece.

## Questions that lead there

1. Take the list 4, -1, 2, 3, 1 with k = 5. What are the running totals?
2. For the total 8, which earlier total would start a piece that sums to 5?
3. Why can the same total appear several times, and what does each appearance mean?
4. What does the empty start, with total 0, add to the count?
5. Why does a negative number break the idea of shrinking a window?

## Traps

- **Only one of the repeats counts.** Ask: "If the total 0 has come up three times, how many pieces end here?" Let them run `all-zeros-count`.
- **Assuming totals only rise.** Ask: "What happens to a window's sum when a negative number arrives?" Let them run `negative-dip`.

## Prerequisites

- Running sums over a list.
- A map from keys to counts.
- Reasoning about how many pieces a list has.
