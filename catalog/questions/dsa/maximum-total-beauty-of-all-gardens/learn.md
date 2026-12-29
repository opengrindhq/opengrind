## Pattern

Fix one choice (how many gardens to finish), settle it greedily, then use binary search on the best level the rest can reach.

## Key insight

For a fixed count, finishing the largest gardens never loses. The flowers left then buy a level, and a higher level never costs less, so one price rules out every level on one side.

## Questions that lead there

1. Show `question`. Which two things can a flower be spent on? What does each one pay?
2. Say we want exactly one of the gardens with 1 and 6 finished. Which one? Show `swap`, one plan at a time, and have them count the planted cells.
3. So if we know how many gardens to finish, which ones are they?
4. What should the leftover flowers do? Why lift several gardens together, and not only the lowest?
5. How high may the level go? What happens if a garden gets to the target?
6. Show `every-count`, then step through it. Why is the third finished garden a bad deal here?
7. With 100,000 gardens and a target of 100,000, what is slow in that?
8. If level 4 fits, what do we know about level 3? If level 6 costs too much, what about any higher level? Show `halve-levels`, then step through it.
9. How can we price a level without visiting every garden? Point at the sum in each step's sentence.
10. When there are enough flowers to finish everything, should we? Show `cap`, then step through it.

## Traps

- **Finishing the smallest gardens first.** Ask which garden needs fewer flowers to finish. Let them run `smallest-first-trap`.
- **Finishing as many as possible.** Ask what the second part of the score becomes when nothing is unfinished. Let them run `one-garden-partial`.
- **Letting the level reach the target.** That garden would be finished, so it can't also pay as the lowest one. Let them run `three-gardens-mixed`.
- **Giving all the leftover flowers to one garden.** It soon passes the next smallest, which is then the lowest. Let them run `five-small-gardens`.
- **Lifting a garden that is already finished.** When the level passes a finished garden's starting count, that garden must stay out of the price. Let them run `ladder-of-five`.
- **No check for gardens that are all finished at the start.** The low counts then pay for a level that isn't there. Let them run `all-already-complete`.

## Prerequisites

- Sorting, and a running total over a sorted list.
- Binary search for the last value that passes a yes-or-no test.
- Saying why swapping two choices can't make the result worse.
