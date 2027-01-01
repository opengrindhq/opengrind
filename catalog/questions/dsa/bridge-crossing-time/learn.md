## Pattern

A simulation that jumps from event to event, with heaps that keep the next worker needed on top: two for those waiting and two for those working.

## Key insight

Who may cross changes only when a worker finishes a step. So the clock can jump to that minute, and at each crossing only one worker matters: the least efficient one waiting on the bank that goes first.

## Questions that lead there

1. Show `question`. Who crosses first, and when do they have a box?
2. While that worker picks up, can anyone else use the bridge?
3. What must we remember about each worker to know who can cross at some minute?
4. Show `scan`, then step through it. At minute 3, a worker is ready on each bank. Who goes, and why?
5. At minute 5 nobody can cross. Which minute should we look at next, and what would we miss by going straight there?
6. How many workers do we look at for each crossing? How much is that for 10,000 boxes and 10,000 workers?
7. Which one worker did each crossing really need? Which one did the wait need?
8. What keeps the first item of a changing group ready?
9. If we sort the workers by `left + right`, how can we compare two of them, ties included?
10. Show `clock`, then step through it. At minute 8, who has just joined the right bank, and who was put in front?
11. The last box lands at minute 11. Why does putting it down not count?

## Traps

- **Sending a free worker before one who holds a box.** Ask: "Someone is ready on each bank. Who does the rule name?" Let them run `priority-trap`, or `example-4` and look at minute 3.
- **Breaking ties toward the smaller number.** Ask: "Two workers have equal sums. Which one is less efficient?" Let them run `tied-sums-unsorted`.
- **Sending workers after every box is taken.** Ask: "All the boxes have someone on the way. What would this worker pick up?" Let them run `more-boxes-than-workers`.
- **Adding the last put.** Ask: "Where is the box when the last crossing ends?" Let them run `single-box-single-worker`.
- **Adding all four durations to rank the workers.** Ask: "Which two steps does the efficiency rule use?" Let them run `decreasing-sums`.
- **Jumping only to the next finished pick.** Ask: "Who else could use the bridge soon?" Let them run `wide-gaps`.

## Prerequisites

- A heap: adding an item, and removing the one on top.
- Sorting that keeps equal items in their original order.
- Following a clock through a small timetable by hand.
