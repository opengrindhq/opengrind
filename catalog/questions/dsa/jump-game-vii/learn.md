## Pattern

Dynamic programming over a string with a sliding window: each answer depends on a range of earlier answers, and a count follows that range as it moves.

## Key insight

A position is reachable when it holds a `0` and at least one position that can jump to it is reachable. Move on by one position, and at most one start joins that range and at most one leaves. So a count of the reachable starts can be kept up to date with two reads.

## Questions that lead there

1. Show `question`. Where can the first jump land? Which of those positions is allowed?
2. Try always landing on the nearest `0`. On `0100110` with jumps of 2 to 3, where does that leave you?
3. Now fix where a jump lands. Which positions could a jump to position `i` have started from?
4. If you knew which of those starts are reachable, how would you decide position `i`?
5. In what order should you decide the positions, so that every start is already known?
6. Show `scan`, then step through it. Why is position 5 crossed out, although it holds a `0`?
7. In the grid, which starts were read more than once? What happens when the range is 50,000 wide?
8. Go from position `i` to the next one. Which starts are new, and which are gone?
9. Do you need to know which start is reachable, or only something about them all?
10. Show `count`, then step through it. What changes the count at position 5, and at position 8?
11. When position `i` holds a `1`, can you skip updating the count?

## Traps

- **Ignoring the shortest jump.** Ask: "How close to position `i` can a jump to it start?" Let them run `min-gap-trap`.
- **Landing on a 1.** Ask: "The count is above zero. Is that enough?" Let them run `landing-trap`.
- **Always taking the nearest 0.** Ask: "What if that one leads nowhere?" Let them run `nearest-zero-trap`.
- **Never taking a start off the count.** Ask: "How far back is that start now?" Let them run `gap-blocked`.
- **Skipping the count when the position holds a 1.** Ask: "Did the range still move?" Let them run `ones-block-end`.

## Prerequisites

- Arrays and a single pass over them.
- Dynamic programming over a single list, at least the idea of saving earlier answers.
