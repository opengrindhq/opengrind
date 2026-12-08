## Pattern

Turn weights into stretches on a line, then pick a random point on that line and see which stretch it lands in.

## Key insight

If index `i` owns as many numbers as its weight, a uniform random number picks each index in proportion to its weight. Keeping the running totals makes the stretches easy to find, and a search over them is fast.

## Questions that lead there

1. If every index had weight 1, how would you pick? What would change if the weights differ?
2. Lay the weights end to end. How long is the whole line, and how long is each index's piece?
3. Choose a random point on the line. How do you tell which piece it is in?
4. Doing that scan on every call costs how much with 10,000 weights and 10,000 calls?
5. What can you store once, up front, so that the piece is easier to find?
6. Which piece does a point that sits exactly on a boundary belong to?

## Traps

- **Ignoring the weights.** Ask: "If index 1 weighs nine times index 0, how often should it come back?" Let them run `wide-pair`.
- **Sorting the weights.** Ask what position 0 means after sorting. Let them run `sorted-trap`.
- **Scanning on every pick.** Ask how long the scan takes with 10,000 weights. Let them run `max-skew`.

## Prerequisites

- Prefix sums: a running total over a list.
- Binary search for the first position that meets a condition.
- Generating a random whole number in a range.
