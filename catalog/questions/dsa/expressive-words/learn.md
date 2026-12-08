## Pattern

Compare two strings side by side, where a stretch is allowed only under a rule about the run lengths.

## Key insight

Stretching never reorders letters, so the runs of the word and the runs of the target must line up one for one. Each pair of runs can then be checked on its own, with the rule that a run can only grow to three or more letters.

## Questions that lead there

1. What does one stretch step do to the length of a run? What must hold after it?
2. Which runs in the target can a shorter run in the word reach?
3. Do the runs of the word and the target have to line up in order? Why?
4. Once the runs line up, what is left to check for each pair?
5. How many times do you need to read each string?

## Traps

- **Growing to two.** Ask: "Can a run of one letter grow into a run of two?" Let them run `short-stretch-trap`.
- **Stretching is needed.** Ask: "Must a run in the word be equal to the run in s, or can it be shorter?" Let them run `stretch-needed-trap`.
- **Shrinking a run.** Ask: "Can letters be removed from a run?" Let them run `too-long-run`.

## Prerequisites

- Walking two strings with an index in each.
- Grouping a string into runs of equal letters.
- Stating a rule for each pair of runs and checking all of them.
