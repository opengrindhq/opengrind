## Scan for the shortest ready task

Walk the clock forward. Each time the processor is free, look at every task that is ready and not yet run, pick the shortest (the lowest number on a tie), and run it to the end. If nothing is ready, move the clock to the next release. This is correct and easy to get right. But each pick scans all remaining tasks, so the work is O(n^2) time and O(n) space. At 100,000 tasks, that is far too much work.

## Sort by release, keep the ready tasks in a min-heap

Two facts make it fast. Tasks only need to join the pool in release order, so sort them by release once. And the pool only ever needs its smallest entry, the pair of duration and number. A min-heap gives that in O(log n).

Each round, if the pool is empty and the next task is released later, move the clock to that release. Then move every task released by the current clock into the heap. Pop the smallest entry, record its number, and advance the clock by its duration.

Walk through example 1, with tasks [[5,3],[1,9],[5,1],[2,2]]. In release order the tasks are 1 (time 1), 3 (time 2), then 0 and 2 (time 5). At time 1, task 1 is the only one ready, so it starts and the clock moves to 10. By then tasks 3, 0 and 2 are all waiting. The heap yields task 2 (duration 1), then task 3 (duration 2), then task 0 (duration 3). The order is 1, 2, 3, 0.

Complexity: sorting and the heap operations cost O(n log n) time in total, and the heap and the sorted order take O(n) space.
