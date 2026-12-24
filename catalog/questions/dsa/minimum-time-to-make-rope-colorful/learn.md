## Pattern

A greedy scan over runs: cut the row into stretches of equal neighbours, and settle each stretch by itself at its lowest cost.

## Key insight

Only one balloon of a run can stay. Keep the one with the largest time, and pay for the rest: the run's sum minus its largest time. The runs do not affect each other.

## Questions that lead there

1. Show `question`. Which balloons clash, and which one of each pair would you take off?
2. How would you find the least time with no cleverness at all? Show `every-set`, then step through it.
3. In that picture, how many balloons are left in every set that counts? Which one stays in the cheapest?
4. How many sets are there for a hundred thousand balloons?
5. On a longer rope, where can a clash happen at all? Show `runs` at its start.
6. Why can't two balloons of one run both stay? Step through `runs`, and ask for each line of the bill before it appears.
7. Colour `k` comes back after `m`. Could those runs ever touch?
8. What must you remember while reading a run? Show `one-pass`, then step through it.
9. The rope ends in the middle of a run. What still has to happen?

## Traps

- **Removing the later balloon of a pair.** Ask: "Is the later balloon always the cheap one?" Let them run `pair-costly-second`.
- **Removing only the cheapest balloon in a run.** Ask: "After you take one balloon from a run of three, do any neighbours still match?" Let them run `triple-run`.
- **Forgetting the last run.** Code that pays only when the colour changes never pays for the run at the end of the rope. Let them run `all-same-colour`.
- **Carrying the largest time into the next run.** Ask what has to start again when the colour changes. Let them run `mixed-runs`.
- **Trying every set of removals.** Ask how many sets a long rope has. Let them run `max-two-colours`.

## Prerequisites

- Scanning a string once and grouping equal neighbours.
- Saying why a choice made inside one group can't hurt another group.
