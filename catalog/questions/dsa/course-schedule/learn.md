## Pattern

Ordering tasks where some tasks must come before others, and spotting when no order exists.

## Key insight

A course can be taken once everything it needs is finished. If the courses cannot be lined up, some of them need each other in a loop. Counting what each course still waits on finds both the order and the loops.

## Questions that lead there

1. Which courses can go first, and what happens to the others when they are done?
2. Can two routes meet at one course without any loop?
3. What does a loop of courses look like, and how would you find one?
4. If you search from every course, how much work is that for 2000 courses and 5000 pairs?
5. When a course finishes, which other courses might now be free, and who has to look at them?

## Traps

- **Treating a shared prerequisite as a loop.** Ask whether two routes that meet at one course form a loop. Let them run `diamond`.
- **Forgetting a course that needs itself.** Ask what a pair like [1, 1] means. Let them run `self-prerequisite`.
- **Only queueing the courses free at the start.** Ask what happens to the courses freed by finishing others. Let them run `chain-three`.

## Prerequisites

- Directed graphs, and how many arrows point into a node.
- Queues and stacks, and what it means to visit a node once.
