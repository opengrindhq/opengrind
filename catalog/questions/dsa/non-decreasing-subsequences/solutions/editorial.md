## Try every pick

Each entry is either kept or dropped, so there are 2^n ways to choose. For each choice, check that the kept entries never drop and that there are at least two. Collect the valid runs in a set, so repeats disappear, and return them. With at most 15 entries this is about 32,000 choices, each checked in at most 15 steps: O(n * 2^n) time. The set holds the answer, so space is O(n * 2^n).

## Grow runs and skip repeats

Build a run one entry at a time. Start from a position, and try every later entry that is not smaller than the last one in the run. Each time a run has two or more entries, record it.

Two equal values at the same step lead to the same set of runs, because the later one can be used in place of the earlier one. So at each step, keep a set of the values already tried, and skip a value once it has been tried there. The set belongs to that step only. Other branches may still need the same value.

On `[1, 2, 2]`, the search starts with 1. At that step it tries the first 2 and records `[1, 2]`, then goes deeper and finds `[1, 2, 2]`. Back at the top, the search tries the second 2 as a first entry, which gives `[2, 2]`. The step that began with 1 also reaches the second 2 at position 2, but the first 2 already covered that value at the same step, so it is skipped there and `[1, 2]` is not listed twice.

Every run is built from its first entry onward, and a drop is never built, so the search only visits valid runs. The work is proportional to the number of runs times the list length: O(n * 2^n) in the worst case, which is also the size of the answer. Extra space beyond the answer is O(n) for the current run and the sets along it.
