## Pattern

Running maximum tracking with custom tie-breaking.

## Key insight

Each keypress duration depends only on the current and preceding timestamps, with the first keypress starting at time 0. Tracking the maximum duration and the best character during a single linear scan avoids sorting and auxiliary storage.

## Questions that lead there

1. When does the first keypress begin, and how do you calculate its duration?
2. Does the problem ask for the single longest press or the cumulative duration of each key across multiple presses?
3. How should equal durations be resolved?
4. Can you update the best candidate in a single pass without storing all durations?

## Traps

- **Summing durations per key.** Accumulating the total time spent pressing a key across repeated presses instead of evaluating individual presses fails `sum-durations-trap`.
- **Ignoring alphabetical tie-breaking.** Failing to update the best key when the duration matches the current maximum but the character is lexicographically greater fails `tie-breaker-second-larger`.
- **First key duration off-by-one.** Treating the first key duration as `release_times[1] - release_times[0]` or 0 instead of `release_times[0]` fails `first-key-longest-trap`.

## Prerequisites

- Linear array traversal.
- Maintaining running extremes.
- Character comparison and lexicographical ordering.
