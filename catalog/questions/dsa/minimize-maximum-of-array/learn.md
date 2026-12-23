## Pattern

Prefix sums: find the level each leading group forces, and keep the highest.

## Key insight

Units only move left, so no unit ever leaves the first few values. One of them must reach the group's average, rounded up. The highest of those levels is the answer.

## Questions that lead there

1. Show `question`. Which value can never give a unit away? What does that say about the answer?
2. Take the first two values as a group. Which moves change their total, and can any make it smaller?
3. Pick a target that no value may pass. When do the first `k` values fit under it?
4. How would you find the lowest target that works, with nothing clever? Show `try-targets`, then step through it.
5. If one target works, what about every higher one? Show `halve-targets`, then step through it.
6. Can one group tell you its lowest level without any guessing? Show `closed-group`, one part at a time.
7. Which group decides the answer? Show `leading-groups`, then step through it.
8. After the third value the level falls. Why does `best` stay where it is?
9. How do we know `best` can really be reached? Show `push-left`, one part at a time.

## Traps

- **Using the whole array's average.** Ask: "Can the first value give anything away?" Let them run `front-heavy-trap`, then `tail-units`.
- **Rounding down.** Ask: "Can two values share 3 units with both at most 1?" Let them run `pair-floor-trap`.
- **Returning the largest value.** Ask: "Can a tall value at the end pass units to the zeros before it?" Let them run `zeros-then-spike`.
- **A 32-bit total.** Ask how large the total of a hundred thousand values can get. Let them run `max-rising`.

## Prerequisites

- Running totals over an array.
- Rounding a division up.
- Binary search, for the second approach only.
