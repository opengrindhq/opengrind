## Pattern

Greedy from the two ends: look inward from the far side, and stop at the first house whose colour differs.

## Key insight

Some widest pair always includes an end house. If the ends match, one house of any differing pair has another colour than both ends. Swap its partner for the end on that side: the pair still differs, and it is at least as wide.

## Questions that lead there

1. Show `question`. When does the distance between two houses count?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. Which pair is the widest of all? What do you know if its colours differ?
4. Now suppose the two ends match. Show `reach-an-end` up to the pair in the middle. Can both of those houses have the colour of the ends?
5. One of them doesn't. Which end could you pair it with, to get at least as far? Show the pair with an end.
6. So which houses do you need to measure from?
7. Standing at the first house, where do you start looking for its furthest partner, and when can you stop?
8. Show `from-both-ends`, then step through it. Each time a partner is found, ask why the crossed-out pairs can't win.

## Traps

- **Assuming the answer is one less when the ends match.** Ask: "Does the house next to an end have to be another colour?" Let them run `lone-middle-house`.
- **Measuring from the first house only.** Ask: "Could a pair that leaves out the first house be wider?" Let them run `far-from-first`.

## Prerequisites

- Positions in a list, and the distance between two of them.
- A loop that goes backwards, and stopping a loop early.
