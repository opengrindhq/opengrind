## Pattern

Topological sort, one layer at a time: take everything that is free, then everything that opened, and count the rounds.

## Key insight

Count what each course still waits on. A course is free when its last prerequisite is taken, and it goes in the very next semester. Taking everything free each time puts every course as early as it can go, so the number of rounds is the answer. If some course is never free, there is a loop, and the answer is -1.

## Questions that lead there

1. Show `question`. Which courses could go in the first semester, and how can you tell from the arrows?
2. Those courses are finished. Which ones open up, and which one still has to wait?
3. How would you find the answer with no cleverness at all? Show `rescan`, then step through it. Before each step, ask which courses the semester can take.
4. Look at the last column of that table. How many times was course 6 checked? What would happen on a line of 10,000 courses?
5. When you take one course, which other courses could become free? Which ones can't have changed?
6. What is the least you must remember about each course to know when it is free?
7. Show `semesters`, then step through it. Before each step, ask which counts drop and which courses open.
8. Course 5 needs 2 and 3. Why is it not taken in semester 2, when course 2 is already finished?
9. Could any plan finish in three semesters? Let them find the chain 2 → 3 → 5 → 6.
10. What happens when two courses need each other? Show `stuck`, then step through it.
11. At the end of `stuck`, the count of semesters is 2. What should the code return, and how does it know?

## Traps

- **Counting one course per semester.** Ask: "Can two courses with no prerequisites share a semester?" Let them run `spread`.
- **Returning the count when there is a loop.** Ask: "Were all the courses taken?" Let them run `cycle-and-free`.
- **Taking a course in the same semester as its prerequisite.** Adding newly free courses to the list being walked does this. Let them run `chain-five`.
- **Taking a course after its first prerequisite, not its last.** Ask: "Course 5 needs both 2 and 3. Is one of them enough?" Let them run `example-4`.

## Prerequisites

- Graphs with arrows, stored as a list of neighbours for each node.
- Going through a graph level by level, with one list for this level and one for the next.
