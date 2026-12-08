## Pattern

Counting stretches with a fixed XOR by pairing running values in one pass.

## Key insight

The XOR of a stretch is the running XOR at its end combined with the running XOR just before its start. So a stretch hits the target exactly when the earlier running value is the current one combined with the target. Count the earlier values with a map, and every matching stretch is found without being listed.

## Questions that lead there

1. How many subarrays does the brute force check for 50,000 elements?
2. If you know the XOR up to two positions, how do you get the XOR of the stretch between them?
3. What does a value XOR itself give?
4. Which earlier running value would pair with the current one to hit the target?
5. If that running value showed up three times, how many pairs does it make?
6. Where should the count start, so stretches beginning at the first element still count?

## Traps

- **Stopping at the first match.** Ask how many pairs a repeated running value can make. Let them run `four-ones`.
- **Only counting from the start.** Ask what happens to a stretch that begins later. Let them run `middle-match`.
- **Adding instead of XOR.** Ask what three equal values give under each operation. Let them run `triple-equal`.
- **Forgetting the empty start.** Ask what happens to stretches beginning at the first element if zero is not in the map. Let them run `four-ones`.

## Prerequisites

- Bitwise XOR, and the fact that equal values cancel.
- Hash maps used as counters.
- Running totals over an array.
