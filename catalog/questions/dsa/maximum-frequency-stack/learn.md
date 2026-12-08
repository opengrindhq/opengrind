## Pattern

A design problem where each operation must be fast. Keep the counts you need up to date, and group the data so the answer to each pop is at hand.

## Key insight

The value to remove is always the newest one among those with the highest count. If you keep one stack per count, the highest non-empty stack holds exactly those values, with the newest on top. A push moves a value up one count. A pop takes from the highest stack and moves that value down one count.

## Questions that lead there

1. Write the scan version out loud. What does one pop cost once the stack has 10,000 values?
2. What must you know about each value to answer a pop without a scan?
3. If two values are tied for the most frequent, which of them should come out? How would you find that one?
4. Suppose you grouped the values by their count. Which group would you look in first?
5. After a pop, what happens to the count of the value that came out? Where should it now be?
6. What happens to the group of the highest count when its last value is removed?

## Traps

- **Taking the oldest tied value.** Ask: "Of 1 and 2, pushed in that order, which is nearer the top?" Let them run `ties-recent`.
- **Keeping a stale count.** Ask: "After you pop a value, how many copies are still in the stack?" Let them run `stale-counts`.

## Prerequisites

- Hash maps for counting, and stacks for last-in, first-out order.
- Designing a class with a constructor and methods that each run quickly.
