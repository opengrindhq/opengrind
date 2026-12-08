## Pattern

A row of neighbours that must differ. Find the places where they clash, and fix each clash at the lowest cost.

## Key insight

Clashes only happen inside a run of equal colours, and the runs do not affect each other. In each run one balloon can stay, and it should be the most expensive, so the removals are everything else.

## Questions that lead there

1. Find a run of three balloons of one colour. How many have to go, at least?
2. If a pair of balloons match and their costs differ, which one should you take off?
3. Once you know the cheapest balloons to remove in a run, is there a better balloon to keep, and why?
4. Can the removals in one run change the cost of another run?

## Traps

- **Removing the later balloon of a pair.** Ask: "Is the later balloon always the cheap one?" Let them run `pair-costly-second`.
- **Removing only the cheapest balloon in a run.** Ask: "After you take one balloon from a run of three, do any neighbours still match?" Let them run `triple-run`.
- **Trying every set of removals.** Ask: "How many sets of removals are there for a hundred thousand balloons?" Let them run `max-two-colours`.

## Prerequisites

- Scanning a string once and grouping equal neighbours.
- Why a local choice inside separate groups can be safe.
