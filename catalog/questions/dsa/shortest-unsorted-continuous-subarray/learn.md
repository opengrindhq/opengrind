## Pattern

Find the two ends of a bad region by scanning from each side with a running extreme.

## Key insight

A value below the biggest value before it has to move right, so the run must reach it. A value above the smallest value after it has to move left. The left end comes from a scan from the right, and the right end from a scan from the left. The run is the stretch between them.

## Questions that lead there

1. Picture the sorted version of the array. Which positions differ from the original?
2. Which of those differing positions are the outermost? How do you find them without sorting?
3. Walk from the left and keep the biggest value so far. When is a value out of place for that scan?
4. Does one scan from the left find the far end of the run? What does the value 6 do in `forward-pass-trap`?
5. Why do you need the smallest value so far from the right as well?

## Traps

- **Off by one at the right end.** A descent between two neighbours puts both of them in the run, not only the first. Ask how many positions one descent covers. Let them run `two-descending`.
- **Two descents side by side.** A run can have several breaks in a row, and each one must be covered. Let them run `descent-pair`.
- **Equal values.** A value equal to its neighbour is not out of place. Ask whether a 2 beside another 2 has to move. Let them run `equal-at-edge`.
- **One scan only.** A scan from the left misses the left end when a big value has to move right. Ask what a single scan can see. Let them run `forward-pass-trap`.

## Prerequisites

- Running maximum and running minimum, one value at a time.
- Sorting, and comparing a list with its sorted copy.
- Reasoning about which positions must lie inside a run.
