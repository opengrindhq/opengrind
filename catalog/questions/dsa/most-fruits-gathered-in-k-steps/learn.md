## Pattern

A window over the spots in order. It grows on the right, and shrinks from the left while its walk costs more than k.

## Key insight

A run of spots costs the trip from the start to its nearer end, plus the gap between its two ends. Adding a spot never makes that cheaper, so a first spot that costs too much is dropped for good.

## Questions that lead there

1. Show `question`. You start on the orange position with 4 steps. Which spots could you reach?
2. Can you take the fruit at 3 and at 6 without passing 4? So what do the spots you collect look like in the list?
3. Show `two-walks` with only the run. Which two positions must the walk reach?
4. Go to the left end first. How many steps is that? Show the first walk.
5. Now the right end first. Which part of the walk changed, and which stayed the same? Show the second walk.
6. So what does any run cost? What if you start outside it?
7. How many runs are there for 100,000 spots?
8. A run from some first spot costs too much. Can a longer run from the same spot fit?
9. A run fits. Do you need the shorter runs with the same last spot?
10. What does that let you do next, and after that? Show `window`, then step through it.
11. What is left in the run when one spot alone is too far away?

## Traps

- **Always going to the left end first.** Ask: "You stand next to the right end. Which end is cheaper to reach first?" Let them run `left-first-trap`.
- **Walking only one way.** The best walk may turn around. Ask what one step right would add before going left. Let them run `cluster-near-start`.
- **Taking everything within k steps.** Each side may be in reach, but not both in one walk. Let them run `tie-around-start`.
- **Counting no trip when the start is outside the run.** You still have to walk to the nearer end. Let them run `left-heavy`.
- **Never letting the run become empty.** A single spot can be too far away. Let them run `one-patch-out-of-reach`.

## Prerequisites

- Arrays, and a running total that is added to and taken from.
- Distance between two positions on a line.
