## Pattern

A scan that keeps one running run and restarts it on a mismatch, where each new value is checked against the value two places back.

## Key insight

Inside a run, only the value two places back matters. When a new value breaks the run, the value just before it can still start a new run with the new value, because any two values always fit. So the restart begins one place earlier, not at the new value.

## Questions that lead there

1. Try every start position. How much work repeats between neighbouring starts?
2. For a new value, which earlier value must it match, if the run is long enough to check?
3. When a run breaks, which earlier value can still begin a valid run?
4. Does a run of one repeated value follow the rule?
5. Once you have the longest run so far, what do you need to keep as you move on?

## Traps

- **Treating equal neighbours as a break.** Ask whether five equal values in a row follow the rule. Let them run `all-equal`.
- **Starting the new run too late.** Ask which value can still pair with the next one after a break. Let them run `pair-start-trap`.
- **Stopping at the first break.** Ask what happens to the rest of the array after the first run ends. Let them run `late-switch-run`.

## Prerequisites

- Scanning an array with an index and comparing values at a fixed distance.
- Keeping a running best value while scanning.
