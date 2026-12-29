## Pattern

Probability dynamic programming along a line: keep the chance of ever landing on each point, and build each one from the points one jump back.

## Key insight

The last jump into a point was a 2 or a 3, never both. So its chance is the chance 2 back times the chance of a 2, plus the chance 3 back times the chance of a 3.

## Questions that lead there

1. Show `question`. Can the token miss the target? How?
2. Which points can the token never land on, whatever the chances are?
3. Say the token has just landed on the target. Where could it have been one jump earlier?
4. If you knew the chance for each of those two points, how would you get the chance for the target? Why do you add, and not multiply?
5. Show `routes-back`, then step through it. What does each box ask, and where does the asking stop?
6. Look at the orange points at the end. What was done twice? What would that cost for a target of 100,000?
7. A point's chance is the same whoever asks. What could you keep, and in what order would you fill it?
8. Show `fill`, then step through it. Which two chances does each new row read, and which jump goes with which?
9. Why are both chances always final when you read them?
10. The last row is filled. What do you compare it with, and what happens when they are equal?

## Traps

- **Swapping the two chances.** Ask: "Which jump takes the token here from the point 2 back?" Let them run `uneven-seven`.
- **Using at least instead of more than.** Ask: "Is 30 percent more than 30 percent?" Let them run `tie-at-two`.
- **Giving point 1 a chance.** Ask: "Which jump lands on 1?" If they start it at 1 like point 0, let them run `example-3`.
- **Expecting all the chances to add up to 1.** One walk lands on many points, so they don't. Dividing by their sum breaks `example-1`.

## Prerequisites

- Filling a list from left to right using earlier entries.
- Multiplying the chances of steps that follow each other, and adding the chances of things that can't both happen.
