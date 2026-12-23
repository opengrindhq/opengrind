## Pattern

A stack of the calls still running, and one pass over the logs that gives each stretch of time to the call on top.

## Key insight

Between two logs at most one call is running: the one that started last and has not ended. So each stretch of time has one owner at most. An end log's unit belongs to the call that ends there, and the next free unit is the one after it.

## Questions that lead there

1. Show `question`. How long does a call last if it starts at 5 and ends at 5?
2. What would you get by adding each call's whole run, from start to end? Show `whole-calls`, then step through it.
3. Why are some units red? What was function 0 doing then?
4. Between two logs next to each other, how many calls can be running? Which one?
5. What keeps the newest call that has not ended within reach?
6. A start log arrives. Who gets the time before it? What if no call was running?
7. An end log arrives. Does its own unit belong to the call that ends, or to its caller?
8. So where does the next free unit stand after a start, and after an end? Show `one-owner`, then step through it.
9. What does the stack hold when a function calls itself? Show `calls-itself`, then step through it.
10. What goes wrong if the caller resumes at the unit where the inner call ended? Show `resume-early`, then step through it.

## Traps

- **Counting the inner call's time for its caller too.** Ask: "While the inner call runs, is the caller on top?" Let them run `parent-and-child`.
- **Resuming one unit too early.** Ask: "The inner call ends at time 1. What is the first unit its caller owns again?" Let them run `child-then-parent`, or step through its picture.
- **Forgetting that the end unit counts.** Ask: "How many units are there from start 0 to end 0?" Let them run `single-at-zero`.
- **Reading the top of an empty stack.** Ask: "Who was running before the first log?" Let them run `sequential-pair`, where the stack is empty again halfway.

## Prerequisites

- Splitting a line of text into its parts.
- A stack, with push and pop.
