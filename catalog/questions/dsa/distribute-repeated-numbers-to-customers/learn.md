## Pattern

Bitmask dynamic programming: one true or false for each group of customers, updated one value at a time.

## Key insight

When a new value arrives, it serves some part of a group, and the earlier values must already serve the rest. Who got which earlier value doesn't matter.

## Questions that lead there

1. Show `question`. What do you need to know about a value in `nums`: where its copies sit, or only how many there are?
2. Can one value serve two customers? When?
3. How would you find an answer with no cleverness at all? Show `tries`, then step through it. Stop at the red box and ask what went wrong.
4. How many ways could there be with 50 values and 10 customers?
5. Suppose two different ways serve the same customers from the same values. Does anything later depend on which way it was?
6. So what is the least we must remember after each value? How many groups do ten customers make?
7. A new value has 3 copies, and a group wants 5. How could the group still be served? Show `groups`, then step through it.
8. Why do we read the rest from the row without this value? Show `short`, and ask what the last box would say if the 6s could be used twice.
9. How could a number stand for a group? How would you step through every part of it?

## Traps

- **Reading the row being filled.** The same copies are handed out twice. Ask: "Who already took those 6s?" Let them run `example-3`.
- **Adding only one customer for each value.** A value can serve two together. Ask who shares the 6s in `example-4`, then let them run `greedy-trap`.
- **Not putting copies back when backing up.** Ask what the counts should be after the red box. Let them run `example-4`.
- **Taking the tightest value for the biggest order.** It can use up the value that two other customers needed together. Let them run `greedy-trap`.

## Prerequisites

- Counting with a hash map.
- Backtracking: make a choice, go on, undo it.
- Bits: reading a number as a set, and the operators `&`, `^` and `<<`.
