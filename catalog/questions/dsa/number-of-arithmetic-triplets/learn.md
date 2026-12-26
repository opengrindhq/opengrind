## Pattern

Put the values in a hash set, then let each number ask for the exact values it needs.

## Key insight

The first number fixes the whole triplet: the middle must be `x + diff` and the third `x + 2 * diff`. The list has no repeats, so each first number starts one triplet or none.

## Questions that lead there

1. Show `question`. Can you find a group of three that climbs by 2 each time? Is there another?
2. How would you count them with no cleverness at all? Show `every-pair`, then step through it.
3. Why is a pair with the wrong gap finished straight away?
4. Take the pair 3 and 5. Before you read on, which third number could work?
5. Now take only the first number, `x`. What must the middle and the third be?
6. How can you find out whether a value is in the list without reading the list again?
7. Show `two-places`, then step through it. For 5, why is 9 never asked for?
8. Why can't one first number start two triplets? Why do we never check the order of the positions?
9. Is it enough to ask only for the third number? Show `ends-only`, then step through it.
10. Must the three numbers be neighbours? Show `neighbours-only`, then step through it.

## Traps

- **Asking only for the third number.** Ask: "2 and 6 are both here. What must stand between them?" Let them run `first-and-third-match-trap`.
- **Checking only neighbours.** Ask: "Can other numbers stand between 1, 4 and 7?" Let them run `typical-arithmetic`.
- **Stopping at the middle number.** One right gap is a pair, not a triplet. Let them run `two-step-trap`.

## Prerequisites

- Looping over a list.
- A hash set, and asking whether it holds a value.
