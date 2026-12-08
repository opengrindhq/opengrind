## Pattern

A scan from one end that keeps a running extreme, so each item is judged against what has already been seen.

## Key insight

A building only has to beat the tallest building to its right. Walking from the right, one number holds that tallest height, and each building needs one comparison.

## Questions that lead there

1. Write the brute force out loud. How many comparisons does it make for a falling row of 100,000 buildings?
2. For one building, which buildings to its right actually matter?
3. If you walk from the far right, what single value do you need to remember?
4. Does a building that is the same height as the one to its right have a view?
5. Your answer comes out in reverse. What do you do with it?

## Traps

- **Looking only at the next building.** Ask: "What if a taller building sits two places to the right?" Let them run `next-only-trap`.
- **Counting ties as a view.** Ask what the statement says about equal heights. Let them run `equal-pair`.
- **Forgetting the order of the answer.** Ask what order the positions were collected in. Let them run `two-falling`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running value while you scan, such as a maximum.
