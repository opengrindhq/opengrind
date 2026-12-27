## Pattern

Sweep line: turn each shift into a change at its start and a change at its end, sort by time, and keep a count for each name as you walk along.

## Key insight

Who is working changes only at a break time. So keep one list of who is working now, apply the few changes at each break time, and the list is right for the whole stretch up to the next one.

## Questions that lead there

1. Show question. Who is working from 3 to 6? Who is working from 8 to 11?
2. Can anyone start or end inside a stretch between neighbouring break times? What does that say about each shift and each stretch?
3. How would you find the names for one stretch with no cleverness? Show every-stretch, then step through it.
4. How many looks is that for 100,000 shifts? Which cells of the grid were wasted?
5. Going from one stretch to the next, who do you really need to hear about?
6. How many times in all does one shift change who is working? Show to-changes, then step through it.
7. Two changes fall at 3, and two at 6. When is it safe to write the next segment?
8. Show walk, then step through it. Before the step at 6, ask what happens to al.
9. At 8 the list is empty. What should be written?
10. Show gap. Let them say what is wrong with the second segment before the last step.

## Traps

- **Writing a stretch that nobody works.** Ask: "Who is working between 3 and 20?" Let them run `disconnected`.
- **Keeping a plain set of names.** Ask: "When one of ann's two shifts ends, is ann gone?" Let them run `same-employee-twice`.
- **Writing a segment after every single change.** Changes that share a time then make a segment that starts and ends at the same moment. Let them run `all-identical`.
- **Joining neighbours that have the same names.** The break time between them still counts. Let them run `same-name-touching`.

## Prerequisites

- Sorting a list of numbers.
- A hash map that counts how often each name appears.
