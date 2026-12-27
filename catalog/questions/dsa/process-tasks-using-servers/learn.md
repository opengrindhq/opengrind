## Pattern

A simulation that jumps from event to event, with two min-heaps: the free servers by weight and index, and the busy servers by finish time.

## Key insight

Place the tasks in the order they arrive. By a task's turn, everyone ahead of it already has a server, so only one second matters: its start. That is its arrival, or the first finish if every server is busy. Return every server that is done by then, and the lightest free one takes the task.

## Questions that lead there

1. Show `question`. Which server takes task 0, and until when is it busy?
2. Task 2 arrives at second 2. Which servers are free at that moment?
3. If two tasks are waiting, which starts first? So in what order can we place them all?
4. What do we need to remember about each server to place the next task?
5. Show `scan`, then step through it. How many servers do we look at for each task?
6. How much looking is that for 200,000 servers and 200,000 tasks?
7. In the scan, which one free server did we need? If all are busy, which one busy server did we need?
8. What keeps the smallest item of a changing group ready?
9. Show `clock`, then step through it. When task 4 arrives, every server is busy. Where does the clock go, and who is free then?
10. Task 5 arrived at second 5. Why does it start at 6, with no jump?
11. When a task starts late, when does its server finish? Step through `no-wait` to see the wrong second used.

## Traps

- **Counting a late start from the arrival.** Ask: "This task waited. From which second does its work count?" Let them run `late-wait-shifts`.
- **Taking the higher index on a tie.** Ask: "Two free servers weigh the same. Who goes?" Let them run `equal-weights-trap`.
- **Picking before every finished server is back.** Ask: "Two servers finish at the same second. Are both in the running?" Let them run `example-4` and look at task 4.
- **Treating a server as busy at the second it finishes.** Ask: "A server works until second 1. Can it start a task at second 1?" Let them run `descending-weights`.
- **Setting the clock back to the arrival.** Ask: "The task ahead started at 6. Can this one start at 5?" Let them run `example-4` and look at the last task.

## Prerequisites

- A min-heap: adding an item, and removing the smallest.
- Comparing pairs by the first value, then the second.
