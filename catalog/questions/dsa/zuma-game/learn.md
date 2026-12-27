## Pattern

A depth-first search over turns, also called backtracking. It skips the gaps that can't matter, and keeps the answer for each row and hand it has solved.

## Key insight

A ball matters only where it touches its own color or splits a pair. Anywhere else it joins nothing and holds nothing apart, so it can stay in the hand. What is left after a turn is the same question with one ball fewer.

## Questions that lead there

1. Show `question`. What can happen after one ball goes in?
2. Show `one-turn`, then step through it. Why must the row be checked again after a clear?
3. Could you tell the best gap by looking? What is the simplest way to be sure? Show `every-gap`, then step through it.
4. After one turn, what question is left?
5. When is the answer 0? When is it impossible?
6. Look at the red gaps in `every-gap`. In which ones did the ball do nothing at all? Show `skip`, then step through it.
7. Would you ever put a ball between two balls that match each other but not it? Show `split-pair`, then step through it. What did the split save?
8. How would two turns look? Show `search`, then step through it. What did the first ball in gap 2 achieve?
9. Why does the orange box have nothing under it?
10. Why sort the hand before the search starts?

## Traps

- **Clearing only once.** Ask what the two sides do when a group between them goes. Let them run `example-2`.
- **Inserting only when three meet at once.** Ask whether a ball that only makes a pair is wasted. Let them run `setup-then-clear`.
- **Inserting only beside the same color.** Ask what happens when four reds meet, and two more are left behind. Let them run `split-a-pair`.
- **Returning 0 when the hand is empty.** Ask what 0 would say about a row that still has balls. Let them run `hand-no-help`.

## Prerequisites

- A function that calls itself on a smaller version of its input.
- Cutting and joining strings.
- A map from a key to a saved answer.
