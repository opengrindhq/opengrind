## Pattern

Breadth-first search from many starts at once, where each step outward is one minute.

## Key insight

Every active bomb goes into the queue at the start, with minute 1. Bombs leave the queue in minute order, so the first chain to reach a bomb gives it its true minute. The last bomb to leave gives the answer, if every bomb was reached.

## Questions that lead there

1. Show `question`. Which bombs explode in minute 1, and which do they set off?
2. How would you find the answer by acting out the minutes? Show `sweep`, then step through it.
3. Why does the sweep collect the active bombs first, and explode them after?
4. How many cells does each sweep read, and how many bombs does it find? What if the chain were 45,000 bombs long?
5. When one bomb explodes, which cells can change? So where do we need to look?
6. Suppose the search starts from one active bomb only. Show `one-start`, then step through it. Where do the minutes go wrong, and why?
7. So which bombs should be in the queue at the start, and with what minute?
8. Show `spread`, then step through it. Look at the minutes in the queue at any step. Why can no later bomb give another an earlier minute?
9. The queue is empty. How do you know whether every bomb exploded? Show `left-over`, then step through it.

## Traps

- **Starting from one active bomb.** Ask in which minute the other active bomb explodes. Let them run `example-4`.
- **Forgetting the bombs no chain reaches.** Ask what is left when the queue is empty. Let them run `lone-bomb-trap`.
- **Counting the first minute as 0.** The active bombs explode in minute 1, so a lone active bomb gives 1. Let them run `single-active`.
- **Setting off bombs at a corner.** A chain only passes up, down, left and right. Let them run `example-3`.
- **Returning -1 whenever no bomb is active.** With no bombs at all, nothing is left unexploded, so the answer is 0. Let them run `no-bombs`.
- **Marking a bomb as seen only when it leaves the queue.** Two neighbours can both add it, so it is counted twice. Ask how many times the middle bomb joins. Let them run `example-4`.

## Prerequisites

- Reading a grid as cells with four neighbours.
- A queue: items join at the back and leave from the front.
