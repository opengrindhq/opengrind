## Pattern

Breadth-first search down a tree, carrying a running total from each parent to its children. The answer is the largest total.

## Key insight

An employee hears the news at their manager's minute plus their manager's wait. The manager's minute already holds every wait further up, so nobody has to climb to the head.

## Questions that lead there

1. Show `question`. Who has the news at minute 0? Who hears it next, and at what minute?
2. Pick the employee at the bottom. Which waits have to pass before they hear? Does their own wait count?
3. How would you find the answer from that, with nothing clever? Show `climb`, then step through it.
4. Look down the head's column in the grid. How many times did we add the head's wait? What happens with 100,000 employees in one line?
5. Suppose you already know when the manager hears. What is the only thing left to add?
6. So in which order should we work out the minutes? What do we need to build from `manager` first?
7. Show `pass-down`, then step through it. Why don't the waits of employees 1 and 2 add up?
8. Is the last employee we take always the last to hear? Look at employee 5.

## Traps

- **Adding up every wait.** Ask: "Employees 1 and 2 hear at the same minute. Does one wait for the other?" Let them run `parallel-branches`.
- **Adding the report's wait instead of the manager's.** Ask whose minutes pass before the report hears. Let them run `branch-with-long-leg`.
- **Climbing from every employee.** Ask how many times the head's wait is added on a line of 100,000 employees. Let them run `large-deep-chain-random`.

## Prerequisites

- A tree given as a list of parents.
- A queue that takes each node once.
- Keeping the largest value seen so far.
