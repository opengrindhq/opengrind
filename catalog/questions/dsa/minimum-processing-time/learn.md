## Pattern

Greedy with sorting: sort the processors and the tasks in opposite orders, then match them four tasks at a time.

## Key insight

Only the longest task of each four sets a finish time. So keep long tasks together, and give the longest four to the processor that is free first.

## Questions that lead there

1. Show `question`. If the processor free at 4 takes the tasks 8, 3, 2 and 1, when is it done?
2. How would you find the best plan with no cleverness at all? Two processors have 70 plans. What about 25,000 processors?
3. Which of a processor's four tasks decides when it is done?
4. Show `four-cores`, only the first four bars. What are the other three cores doing after their short tasks end?
5. Which tasks could you put on those three cores without moving the finish? Show the rest of `four-cores`. What does that save the other processor from?
6. So how would you split all the tasks into fours?
7. Now you have the groups. Show `trade`, only the first two bars. Why is the second bar so bad?
8. Let the two trade groups. Why must both finishes be no later than the old worst one? Show the second pair of bars.
9. Would that trade ever do harm, whatever the numbers are?
10. What could you do to both lists at the start, so the right group is always next? Show `hand-out`, then step through it.
11. Which processor sets the answer in `hand-out`? Is it always the same one?
12. What if both lists were sorted the same way? Show `shortest-first`, then step through it.

## Traps

- **Handing out the shortest tasks first.** Ask: "Which processor is left with the longest task?" Let them run `longest-task-trap`.
- **Giving each processor one long task.** Ask: "What does a long task cost when it runs beside a longer one?" Let them run `example-1`.
- **Leaving the processors in the order given.** Ask: "Is the first processor in the input always the first one free?" Let them run `three-unsorted`.
- **Reading the last task of a group as its longest.** Ask: "The tasks go from longest to shortest. Where in the group is the longest?" Let them run `example-2`.
- **Returning the last processor's finish.** Ask: "Can a processor that starts early still finish last?" Let them run `example-3`.

## Prerequisites

- Sorting a list in either direction.
- Walking a list in steps of four.
- Saying why a greedy choice is safe, at least informally.
