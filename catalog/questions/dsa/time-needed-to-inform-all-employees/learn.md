## Pattern

A message or a job that moves down a tree from the root, where each step adds its own delay. The answer is the latest arrival time.

## Key insight

Each employee's arrival time is the arrival time of their manager plus the manager's own wait. Passing times down from the head once is enough, and no employee needs to walk up to the head.

## Questions that lead there

1. Who knows the news at minute 0? Who hears it next?
2. When does a direct report hear the news? What does it depend on?
3. Once you know an employee's hearing time, how do you get their reports' hearing times?
4. Does an employee's own wait change when they hear, or only when they pass it on?
5. Which employee's hearing time is the answer?
6. How many times does each employee need to be looked at?

## Traps

- **Adding up every wait.** Ask: "Two managers on the same level start at the same minute. Does the second wait for the first?" Let them run `parallel-branches`.
- **Charging the receiver's wait.** Ask whose time the wait is, and when that person starts. Let them run `branch-with-long-leg`.
- **Walking up from every employee.** Ask how many times the head's wait is added on a line of 100,000 employees. Run it on `large-deep-chain-random`.

## Prerequisites

- Trees as parent lists, and walking down from a root.
- A queue or stack to visit each node once.
- Keeping a running maximum.
