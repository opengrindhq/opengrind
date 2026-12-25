## Pattern

Overlapping intervals of equal length, in start order. One pass over neighbouring pairs adds up what each interval covers before the next one begins.

## Key insight

Let each strike count only the seconds before the next strike lands. It adds the smaller of its duration and the gap to the next strike. The last strike has no next one, so it adds its full duration.

## Questions that lead there

1. Show `question`. The first strike would last four seconds on its own. What happens when the second one lands?
2. How would you count the poisoned seconds with no cleverness at all? Show `mark-seconds`, then step through it.
3. In that run, how many marks were made, and how many seconds were counted?
4. What happens to the work when the duration is ten million?
5. Two strikes share some seconds. If only one of them may count those, why is the later one a good choice?
6. Then how many seconds does a strike count when the next one lands before its poison runs out? And when the next one lands long after?
7. Which strike has no next one, and what does it add? Show `cut-at-next` at its start.
8. Step through `cut-at-next`. Before each step, what is the gap, and what will this strike add?
9. What does a strike add when the next one lands in the same second?

## Traps

- **Adding every duration in full.** Ask: "Which seconds do both strikes cover, and how often did you count them?" Let them run `overlap-trap`.
- **Adding the whole gap.** Ask: "The next strike is far away. Is the target poisoned all that time?" Let them run `far-apart`.
- **Leaving out the last strike.** A loop over pairs never adds it. Ask what the loop does with one strike. Let them run `single-strike`.
- **Marking one second too many.** A strike at t covers seconds t to t + duration - 1. Ask which seconds a strike of duration 1 covers. Let them run `single-strike`.

## Prerequisites

- Walking a list in order and comparing neighbours.
- Counting the integers from a start to an end.
