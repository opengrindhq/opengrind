## Pattern

Walk a list once and hold on to the best item, with a tie rule that says which of two equals to hold.

## Key insight

Lengths come from two finish times in a row. Once a task has lost to another it is out for good, so one remembered task, the best so far, is enough.

## Questions that lead there

1. Show `question`. Employee 1's last task finished at 9, the largest number in the log. How long did they work on it?
2. So what did you have to look up in the log to work that out?
3. Try the same on the very first entry. Where does that task start?
4. Suppose you write all four lengths down. How would you get the answer from that list, ties included?
5. The first length is 2 and the second is 4. Could anything later in the log make the 2 the answer?
6. Then which lengths can you throw away, and what must you still hold when you read the next entry?
7. Show `scan`, then step through it. Have them say the length and the new box before each step.
8. Stop at the third task. Employee 0 has the smallest id in the log, so why is the task out?
9. Show `tie` and stop before the last step. Both tasks are 5 long. Who belongs in the box?
10. Swap the two employees in your head. What happens at the last step now?
11. Show `first-skipped`, then step through it. Which task does this version never measure, and what does that cost it?

## Traps

- **Forgetting the first task.** The loop starts at the second entry and nothing looks wrong on most logs. Ask how long the first task is. Let them run `first-task-longest`.
- **Keeping the first of a tie.** The condition only says "longer". Ask what it does with two tasks of 5. Let them run `tie-trap`.
- **Letting the last of a tie win.** The condition says "at least as long", so the later id always wins. Let them run `tie-two-tasks`.
- **Comparing the ids before the lengths.** Ask whether employee 0 can win with a task of 3 against a task of 4. Let them run `example-1`.
- **Saving the finish time only when a task takes over.** Ask where the third task starts, when the second one is out. Let them run `example-1`.

## Prerequisites

- Looping over a list of pairs.
- Keeping the largest value seen so far in a variable.
