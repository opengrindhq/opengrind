## Pattern

Maximum bipartite matching with augmenting paths: give each student one search, let it pass through held jobs to their holders, and shift everyone along when it ends at a free job.

## Key insight

A held job is not a dead end. If its holder can take another job, it becomes free, and asking whether they can is the same question again.

## Questions that lead there

1. Show `question`. What may two students in the same column not do?
2. What is the simplest way to hand out jobs in one pass down the rows? Show `first-free`, then step through it.
3. Student 2 got nothing. Which earlier choice caused that, and did it have to be made that way?
4. Student 0 also likes job 1. What is in the way there?
5. Who would have to move first? Show `chain`, and step until two students have a job.
6. Step to the end of `chain`. Count the blue arrows before and after. Will such a chain always gain exactly one? Why?
7. What do you ask student 2, and what do you ask student 0? Is it the same question?
8. Show `ask-holder`, then step through it. What does each orange cell lead to?
9. How often should one search ask for the same job?
10. Student 3's search failed. Show `left-out`, and step to the last turn. Which students did it reach, and which jobs do they like between them?
11. Could any other plan give all three of them a job?
12. How many cells can one search read? And all the searches together?

## Traps

- **Never taking a job back.** Ask: "Student 0 took job 0. Was it the only one they liked?" Let them run `greedy-trap`.
- **Letting the holder move only to a free job.** Ask: "What if the holder's other job is held too?" Let them run `staircase-trap`.
- **Keeping one visited list for all the turns.** Ask: "Who marked job 0, and in whose turn? Can student 1 still ask for it?" Let them run `example-1`.
- **No visited list at all.** Ask: "Student 0 is asked to move, and the only job they like is the one they hold. What do they ask for next?" Let them run `example-3`.
- **Finding a chain but not writing down the new holder.** Ask: "Student 2 got job 0. Who does your list say holds it?" Let them run `example-4`.

## Prerequisites

- Reading a matrix by row and column.
- Depth-first search written as a function that calls itself.
