## Pattern

A walk that must hold back items until it knows they can be written out, so that a run of falls comes out in reverse.

## Key insight

A number can only be written out when the next step is a rise. Until then the next number is smaller, so the number has to wait. Holding each waiting run and writing it last-in first-out gives the smallest permutation.

## Questions that lead there

1. If the next step is a fall, what can you say about the number after it?
2. So when is it safe to write the current number, and when must it wait?
3. In a run of waiting numbers, which one should come out first?
4. What data structure gives you the newest waiting number first?
5. When the run ends with a rise or the end of the pattern, what happens to everything waiting?

## Traps

- **Writing the run in order.** Ask what a run of two falls looks like. Let them run `down-then-up`.
- **Stopping one short.** Ask how many positions a run of falls touches. Let them run `one-down`.
- **Forgetting the last run.** Ask what happens to the numbers still waiting when the pattern ends. Let them run `up-then-down`.

## Prerequisites

- Lists and their operations at both ends.
- Reasoning about the lexicographic order of a permutation, that is, which number to place first.
