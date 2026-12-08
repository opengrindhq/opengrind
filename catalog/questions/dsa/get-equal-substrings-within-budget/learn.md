## Pattern

A stretch that grows on the right and shrinks on the left, while a running total stays within a limit.

## Key insight

Each letter costs something that is never negative. So when the stretch is over budget, moving its left end forward can only make the total smaller, and the right end never has to move back. One pass covers every stretch that could be the answer.

## Questions that lead there

1. Try every start for a moment. How many stretches is that for a hundred thousand letters?
2. If a stretch is over budget, which change would fix it without throwing away the rest?
3. Does the total need to be added up from scratch each time the stretch changes?
4. Can a letter that you dropped from the left ever be needed again?
5. Where in the loop should you record the length, so it is only counted when the stretch fits?

## Traps

- **Starting over.** Ask what the cheap letters after the expensive one could still do. Let them run `reset-trap`.
- **Checking one letter at a time.** Ask whether a budget is for each letter or for the whole stretch. Let them run `each-cheap-sum-dear`.

## Prerequisites

- Running totals and updating them when an item is added or removed.
- Reading characters by position and taking their codes.
- Thinking about the cost of a brute force over all pairs of ends.
