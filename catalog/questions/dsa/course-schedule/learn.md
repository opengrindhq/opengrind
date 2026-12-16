## Pattern

Topological sort: keep taking whatever waits on nothing. If something is always left waiting, there is a loop.

## Key insight

Taking a free course lowers the count of every course that needed it. A course in a loop always waits on another one in the loop, so its count never reaches zero.

## Questions that lead there

1. Show `question`. Which courses could you take first, and how can you tell from the arrows?
2. What would the arrows look like if no order worked?
3. How could you check whether one course is in a loop? Show `search`, then step through it. Before each step, ask where the arrows lead. Then show `no-loop`, and ask when you can be sure there is none.
4. Look again at the table in `search`. What work is done again and again? How much is that for 2,000 courses and 5,000 pairs?
5. If you could take one course right now, which would it be? What changes for the courses that need it?
6. What is the least you must remember about each course to know when it becomes free?
7. Show `take`, then step through it. Before each step, ask which counts will drop and whether any course becomes free.
8. At the last step nothing is free. Why can't any of the courses left ever be taken?
9. So what do you compare at the end to get the answer?

## Traps

- **Calling two arrows that meet a loop.** Ask: "Courses 1 and 2 both need 0, and 3 needs both. Is there an order?" Let them run `diamond`.
- **Only taking the courses that are free at the start.** Ask: "What happens to course 1 once course 0 is taken?" Let them run `chain-three`.
- **Forgetting a course that needs itself.** Ask what the count of course 1 is for the pair [1, 1], and what could lower it. Let them run `self-prerequisite`.
- **Turning the arrows round.** In a pair [a, b], course b comes first. Ask which of the two has the arrow coming in.

## Prerequisites

- Graphs with arrows, stored as a list of neighbours for each node.
- Keeping a list of things still to do, as a queue or a stack.
