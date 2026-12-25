## Pattern

Brute force over every group of three positions, checking each rule as soon as its values are known.

## Key insight

With at most 100 values there are few enough triples to check each one. All three gaps must pass, and a first gap over its limit rules out every triple that starts with that pair.

## Questions that lead there

1. Show `question`. What has to hold for three values to make a good triple?
2. How many triples are there in a list of 100 values? Is that too many to try?
3. How do you pick three positions so that no triple comes up twice?
4. Show `every-triple` at its start. What is one blank cell of the grid of triples?
5. Once the first two values are chosen, which gap do you already know?
6. If that gap is over its limit, does the third value matter? Step through `every-triple` until 18 and 11 come up, and a cell is crossed out with no third value tried.
7. In the picture, 18 to 14 and 14 to 11 both pass. Why does that triple still fail?
8. What happens to a gap equal to its limit?
9. When does skipping a row save nothing, and what is the cost then?

## Traps

- **Forgetting the outer pair.** Ask: "Does the rule about the first and last values still apply when the two inner gaps pass?" Let them run `outer-pair-too-far`.
- **Strict comparisons.** Ask: "Is a gap of exactly 1 allowed when the limit is 1?" Let them run `exact-limits`.
- **Stopping at the first pair that is too far apart.** A later second value may be close enough again, so skip only this pair. Let them run `scattered`.
- **Counting equal values once.** Triples are positions, so the same values at other positions count again. Let them run `zeros`.

## Prerequisites

- Nested loops over positions in a list.
- The absolute difference between two numbers.
