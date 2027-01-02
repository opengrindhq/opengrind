## Pattern

Hamming distance: read two equal-length strings side by side and count the positions that differ.

## Key insight

One change touches one position. So every difference costs its own change, and the count of differences is the fewest changes needed.

## Questions that lead there

1. Show `question`. Which positions of `b` are already right?
2. How would you turn `b` into `a` by hand, one change at a time?
3. Show `fix-first`, then step through it. Which cells does each scan read again?
4. With 100,000 letters that all differ, how many changes are made? How many letters does each scan read?
5. After you fix position 0, can position 4 become right or wrong because of it?
6. So what does one position cost when its letters match? When they differ?
7. Do we need to build the new string at all? Show `one-pass`, then step through it.
8. Could a cleverer plan use fewer changes than that total?
9. What if the total is exactly `k`? Show `exact-limit`, then step through it.

## Traps

- **Refusing to use the last change.** The test is "at most `k`", so a total equal to `k` passes. Let them run `exact-budget` with `<`.
- **Comparing which letters appear, not where.** `abc` and `cba` hold the same letters, yet two positions differ, and letters can't be moved. Let them run `reversed-short`.
- **Counting the matches.** Ask what a matching position costs. Let them run `example-2`, where only one position matches.

## Prerequisites

- Reading a string by position.
- A single loop with a counter.
