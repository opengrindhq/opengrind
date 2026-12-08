## Pattern

Cancel the pairs first, then use what is left to pull the two singles apart.

## Key insight

Equal numbers cancel when combined bit by bit, so combining the whole list leaves only how the two singles differ. One bit where they differ is enough to put them in separate groups, and each group then holds exactly one single.

## Questions that lead there

1. A count per value works. Which part of the statement rules it out?
2. What does it mean for a value to appear twice, if you only care about what is left after pairing?
3. If you combined every number into one value, what would that value say about the two singles?
4. Could the two singles be told apart by one bit? Which bits could that be?
5. Once you split on that bit, what does each group hold?

## Traps

- **Splitting on the last bit.** Ask whether the two singles must differ in their last bit. Let them run `trap-same-parity`.
- **Both answers odd.** Ask what the parity split returns when both singles are odd. Let them run `trap-both-odd`.
- **Sorting and skipping one place.** Ask what happens to the next pair after a single. Let them run `typical-unsorted`.
- **Negating the combined value.** Ask what happens in a 32-bit language when it is the smallest integer. Let them run `total-is-smallest-int`.

## Prerequisites

- Binary numbers and bitwise operations on them.
- Saying why a pair of equal values cancels, at least informally.
