## Pattern

Search over the answer itself. Ask a yes or no question about one candidate answer, and use the reply to halve the range.

## Key insight

Once enough bouquets can be made on some day, they can still be made on every later day. That turns the question into a line: too early on one side, enough on the other. Checking one day takes a single pass over the row, so the search needs only a few dozen checks.

## Questions that lead there

1. On one fixed day, how would you count the bouquets that could be made?
2. If the bouquets are possible on day d, what about day d plus one?
3. Given that, what does one test on a day tell you about the days before it and after it?
4. What range of days should the search start from, and when can it stop?
5. When is the answer -1, and how can you spot that before searching?

## Traps

- **Earliest blooms only.** Ask: "Do the first bushes to bloom have to stand next to each other?" Let them run `scattered-trap`.
- **One bouquet per run.** Ask: "How many bouquets of three can a run of six bushes make?" Let them run `long-run-trap`.

## Prerequisites

- Counting runs in a row with one pass.
- Halving a range of numbers until one value is left.
