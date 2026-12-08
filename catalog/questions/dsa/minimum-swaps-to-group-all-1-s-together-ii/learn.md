## Pattern

A window of fixed length that slides one step at a time, here round a circle.

## Key insight

Every one has to end up in one run, so the run's length is the number of ones. Each swap brings one outside one into the run, so the answer is that count minus the most ones any run of that length already holds. Moving the run one step changes its count by at most one in each direction.

## Questions that lead there

1. How long must the final run of ones be?
2. If a run already holds some ones, how many swaps does it still need?
3. Can a run cross from the last position to the first? What does that change?
4. When the run moves one step, how many positions leave it and how many join it?
5. So how can you get every run's count without counting it again?

## Traps

- **Stopping the run at the last index.** Ask: "Could the best run start near the end and carry on at the start?" Let them run `wrap-trap`.
- **Reporting the ones held, not the swaps.** Ask: "When every one is already together, how many swaps are needed?" Let them run `all-ones`.
- **Forgetting an array with no ones.** Ask what the answer is when there is nothing to group. Let them run `all-zeros`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running count as a window moves.
