## Try every reading of the stars

Each `*` has three readings: `(`, `)` or nothing. With `k` stars there are `3^k` combinations. For each one, read the line from left to right and check that it is balanced. This is correct, but with 40 stars there are more than 10^19 combinations. It takes O(3^k * n) time and O(n) space. At 100 characters this is still too many to run.

## Track the range of open-bracket counts

Read the line from left to right and keep two numbers instead of trying combinations. `low` is the fewest open brackets any reading of the prefix can leave, and `high` is the most.

- `(` adds one to both.
- `)` takes one from both.
- `*` takes one from `low`, as a `)` or nothing, and adds one to `high`, as a `(`.

If `high` ever drops below zero, no reading closes that `)`, so the answer is false. `low` can't stay below zero, because a reading can always leave nothing open, so clamp it at zero. At the end the line is balanced when `low` is zero, since some reading then leaves nothing open.

Here is the walk through `*)(*`:

| Character | low | high | Note |
|---|---|---|---|
| start | 0 | 0 | |
| `*` | 0 | 1 | low would be -1, so it is clamped to 0 |
| `)` | 0 | 0 | high is still 0, so the line can go on |
| `(` | 1 | 1 | |
| `*` | 0 | 2 | low is 0 at the end, so the answer is true |

Each character is one step, so it takes O(n) time and O(1) space.
