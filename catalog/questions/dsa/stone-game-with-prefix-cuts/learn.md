## Pattern

A two-player game where every turn takes from the front. Name the state by one place in the row, work backwards from the end, and keep how far ahead the player to move finishes.

## Key insight

The merged stone is always the sum of the original stones up to the last cut. So a cut is worth its prefix sum minus the other player's lead. The best of the later cuts is our lead if we skip a cut, and their lead if we make it.

## Questions that lead there

1. Show `question`. Ada takes the first two stones. What does the row look like now?
2. Is it safe to take the largest sum? Show `largest-sum`, then step through it. What could Ben have done instead?
3. In that picture, what does the leftmost stone stand for after each turn, in terms of the original stones?
4. So what does a cut at stone 3 score? Does it matter which cuts came before?
5. After our cut the other player moves. If they finish ahead from there, how does that go into our sum?
6. Show `every-cut` and step through it. Why start from the right? What do you notice going up a column?
7. When we move one place left, how many of the cuts are new?
8. Skip a cut, and which cuts can we choose from? Make it, and which can the other player choose from? Show `running-best` and step through it.
9. Why does the walk stop at stone 1, and what is the best worth before it starts?

## Traps

- **Taking the largest sum.** Ask: "What does that leave the other player?" Let them run `trap-longer`.
- **Adding the other player's lead.** Ask whether it helps or hurts us. Let them run `example-1`.
- **Starting the best at zero.** Ask what happens when every turn loses points. Let them run `example-3`.
- **Walking down to stone 0.** Ask how many stones that turn would take. Let them run `pair-mixed`.
- **Stopping the walk at stone 2.** Ask which first turn was never tried. Let them run `example-2`.

## Prerequisites

- Prefix sums.
- A single pass over a list that keeps a running best.
- Filling a list from its last entry back to its first.
