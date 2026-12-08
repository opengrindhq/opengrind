## Pattern

Intervals that come in order and may overlap. Look at each pair of neighbours, and count only the part that is not already counted.

## Key insight

A strike's poison is cut short exactly when the next strike lands. So each strike adds the smaller of its duration and the gap to the next strike, and only the last strike adds its full duration.

## Questions that lead there

1. Work the first example by hand. How many seconds does the strike at 3 contribute, and what ends it?
2. What happens to the poison from a strike when another strike lands before it runs out?
3. If two strikes overlap, how many seconds should the overlap add to the total?
4. Which strike is never cut short by a later one?
5. Can you find the answer by looking at only neighbouring pairs of strikes?

## Traps

- **Adding every duration.** Ask: "If two strikes are one second apart, how many seconds are poisoned between them?" Let them run `overlap-trap`.
- **Ignoring the gap.** Ask what a long gap does to a short duration. Let them run `far-apart`.
- **Gaps shorter than the duration.** Ask what the strike at second 2 is cut to by the strike at second 3. Let them run `gap-trap`.

## Prerequisites

- Walking a sorted list and comparing neighbours.
- The idea of counting a range of integers from a start and an end.
