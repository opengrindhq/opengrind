## Pattern

Keep a sorted run at the left end and a sorted run at the right end, and cut out what lies between them. Two pointers walk the join.

## Key insight

The part you keep is a sorted run from the left end joined to a sorted run from the right end. For each left run you keep, the right run must start at the first place where its values are not smaller than the last kept left value. As the left run grows, that place only moves right, so one pass over both ends finds the best join.

## Questions that lead there

1. Which part of the row is already sorted when you read it from the right?
2. If you keep that whole right part, how many values are removed?
3. If you also keep some of the left part, what must be true where the two parts meet?
4. As the left part gets longer, does the right part have to start earlier or later?
5. So how many steps does one pass over both ends take?

## Traps

- **Keeping only one sorted end.** Ask whether the left values can stay too. Let them run `prefix-trap`.
- **Joining two runs without looking at the meeting values.** Ask what the last kept left value must be compared with. Let them run `fit-trap`.
- **Calling equal neighbours out of order.** Ask whether a row of equal values needs any removal at all. Let them run `all-equal-row`.

## Prerequisites

- Scanning a list from either end.
- Pointers that only move in one direction.
