## Pattern

Binary search on the answer: pick a number of CPUs, test whether it is enough, and rule out every count on one side of it. The test serves the processes in ready order.

## Key insight

Every process runs equally long, so CPUs free up in the order they were given work. With k CPUs, a process waits only for the one k places before it. More CPUs never hurt, so one test settles a whole side.

## Questions that lead there

1. Show `question`. When is the last of these done if nobody waits? Could any number of CPUs make that sooner?
2. Must every process start the moment it is ready? What is the only thing that has to hold?
3. Suppose I give you two CPUs. How would you check whether they are enough?
4. In which order would you serve the processes? Would trading two of them ever help, when all run equally long?
5. Two CPUs are busy. Which one will be free first, and which process is it running?
6. So with k CPUs, whose end does a process wait for?
7. Show `add-one`, then step through it. At each step, ask when this process begins, and why.
8. D is too late with one CPU. Do you need to look at E and F?
9. All 100,000 processes are ready at once. How many tests does adding one CPU at a time need?
10. Three CPUs are enough. What do you know about four? One is too few. What about anything less?
11. Which count is certainly enough? Which one would you test first? Show `halve-counts`, then step through it.
12. When the middle count is enough, why does hi move onto it and not below it?

## Traps

- **Counting overlaps as if nobody may wait.** Ask: "Does this process have to start right away?" Let them run `example-4`, where that count says 3 and the answer is 2.
- **Not sorting first.** Ask: "Is the first process in the list the first to be ready?" Let them run `unsorted-order`, where serving the list as given says 2 and the answer is 1.
- **Leaving the duration out of the target.** Ask: "The last process is ready at 3. Is it done at 3?" Let them run `example-1`, where that mistake says 4 and the answer is 2.
- **Throwing away a count that passed.** Ask: "Four CPUs were enough. Could four be the answer?" Let them run `rising-eight`, where moving hi below the middle says 3 and the answer is 4.

## Prerequisites

- Sorting a list.
- Binary search on a sorted list.
