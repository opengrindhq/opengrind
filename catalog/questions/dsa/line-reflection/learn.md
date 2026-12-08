## Pattern

A symmetry check: fix the mirror line from the outermost values, then look up each point's mirror.

## Key insight

A reflecting line must send the smallest x to the largest x. That single total fixes the line, so each point's mirror is one lookup away.

## Questions that lead there

1. If the set is reflected, which point must land on which? Think about the extremes.
2. Given that pairing, where is the line?
3. What does a reflection do to a point's height?
4. How many candidate lines would you check if you tried each point's partner?
5. Can you check every mirror with one lookup each?

## Traps

- **Comparing only x values.** Ask: "Does a mirror keep its height?" Let them run `same-x-other-y`.
- **Using the first and last input points.** Ask: "Is the input sorted?" Let them run `unordered-axis`.
- **Forgetting repeated points.** Ask what happens when a point appears twice. Let them run `stacked-copies`.

## Prerequisites

- Reflection across a vertical line: x becomes the mirror value and y stays.
- Sets and fast membership checks.
