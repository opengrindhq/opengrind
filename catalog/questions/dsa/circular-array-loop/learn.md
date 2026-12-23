## Pattern

Follow a chain of jumps from each start, and label every index with the walk that reached it, so no index is explored twice. This is cycle detection where each index has one way out.

## Key insight

Each index has only one route out. Once a walk through an index has ended without a loop, every later walk through it would end the same way. So a walk can stop at an earlier walk's label, and its own label means it has gone round a loop.

## Questions that lead there

1. Show `question`. Where does each jump land? Which of these loops counts, and which rule does the other one break?
2. Pick one index and follow its jumps. What are all the ways that walk can end?
3. How would you find a loop with no cleverness at all? Show `every-start`, then step through it.
4. The walk from index 4 never comes back to 4. What is it going round, and how does the code know to give up?
5. Which indices did several walks look at? What did the later walks learn that the first one hadn't?
6. So what could a walk leave behind to save the later ones the trip?
7. A walk meets a label. What does it mean if the label is an earlier walk's? What if it is its own? Show `label-walks`, then step through it.
8. A walk stops at an index that jumps the other way. Should it label that index?
9. What goes wrong if the direction is checked only where a walk starts? Show `mixed`, then step through it.
10. How many labels are written in all, and what does that make the cost?

## Traps

- **Checking the direction only at the start.** Ask: "What if the walk changes direction halfway?" Let them run `mixed-sign-trap`.
- **Counting a jump onto the same index.** Ask whether a loop of one index counts by the statement's rules. Let them run `self-loop-only`.
- **Treating any label as a loop.** Ask whose label it is, and whether this walk has been here before. Let them run `rising-steps`.
- **Waiting to come back to the start.** Ask what happens to the walk from index 4 in `example-4`, which leads into a loop but isn't on it.
- **A negative index after wrapping.** Ask what `%` gives for a negative number in their language. Let them run `all-backward-ring`.

## Prerequisites

- Arrays, and the remainder (`%`) for wrapping round.
- Following a chain of links until it repeats.
