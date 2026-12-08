## Pattern

A ring becomes a line once you write it twice. Then one left-to-right pass with a list of waiting positions finds every answer.

## Key insight

Write the list twice, end to end. Each position's answer lies within the next full lap of this longer line. A pass over the longer line keeps the positions still waiting for a larger value, and each new value answers every waiting position it beats.

## Questions that lead there

1. For a position near the end of the list, where does its search have to go?
2. What if the list simply continued past its end? What would the search for each position look like then?
3. How far forward does any search ever need to go? Could it need more than one full lap?
4. When a new value arrives, which earlier positions does it answer? Are they the most recent waiting ones, or the oldest?
5. Once a position has an answer, does it need to wait any longer?
6. Which positions can be answered during the first walk, and which need the second?

## Traps

- **Stopping at the end of the list.** Ask: "What can the last value find on a ring?" Let them run `wrap-trap`.
- **Counting an equal value as larger.** Ask whether a value is strictly larger than an equal copy of itself. Let them run `equal-trap`.
- **Walking the list only once.** Ask what happens to the positions still waiting when the first walk ends. Let them run `typical`.

## Prerequisites

- Stacks: pushing, popping and reading the top.
- Modulo arithmetic, for wrapping positions around a list.
