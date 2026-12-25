## Sweep second by second

A closed cell opens later, but you can't stand still and wait for it. You have to keep moving, and it isn't clear when you can be back beside it.

The simplest way is to follow the clock. Keep the set of cells you could be on at this second. For the next second, step from each of them to every neighbour that is open by then. Stop when the bottom-right cell is in the set.

The picture below does this on the fourth example. Watch the first three seconds, and then the two tints.

<figure data-figure="sweep"></figure>

This is correct, because it follows every possible move. It only gets stuck at the start. If both neighbours are still closed at second 1, the next set is empty and the answer is -1.

But it is slow. The clock may run for about 100,000 seconds, and each second can go over half the grid again. With T for the answer, that is O(T · m · n) time and O(m · n) space.

## Earliest second per cell, smallest second first

The sweep visits the same cells again and again. We would like to know each cell's earliest second and visit it once.

Look at the tints again. Each move changes the second by one and takes you to a neighbour. So **a cell can be stood on only at even seconds, or only at odd ones.** Whether a number is even or odd is called its parity.

This tells us what waiting costs. Step back to the cell you came from, which is still open, then return. That takes two seconds, and you can repeat it. The picture below waits beside two cells of the example.

<figure data-figure="waiting"></figure>

Say you are on a cell at second `t`, so your first chance to step on is `t + 1`:

- If the neighbour is open by then, enter it at `t + 1`.
- If it is closed and the wait from `t + 1` is an even number of seconds, enter it when it opens.
- If the wait is odd, enter it one second after it opens.

The start is the one place with no cell to step back to. If one of its neighbours is open at second 1, you can use that one to wait. If both are closed, return -1. In every other case the corner can be reached.

Now take cells in order of time. Of all the cells waiting with a second, take the smallest. Then give each neighbour its second by the rule above.

<figure data-figure="smallest-first"></figure>

This is Dijkstra's algorithm, where the cost of a move depends on when you make it. A min-heap, which always hands back its smallest item, holds the waiting cells.

### Why it's correct

Every other way to the cell we take goes through a cell that is still waiting. That one has no smaller second, and moves only add time. So the second is final.

Being early never hurts either. If you can be on a cell at `t`, you can wait and be there at `t + 2`, `t + 4` and so on. So one number per cell is enough.

### Near misses

- **Entering a closed cell the second it opens** returns 3 on `parity-trap`, but the answer is 4. The corner can only be stood on at even seconds.
- **Always entering one second after it opens** returns 5 on `wait-extra-trap`, but the answer is 4. There the wait is even, so nothing extra is needed.
- **Leaving out the check at the start** returns 4 on `stuck-at-start`, but the answer is -1. The code waits by stepping back and forth, and there is nowhere to step.

### Cost

Each cell is taken once and looks at four neighbours. Each heap operation takes O(log(m · n)). That makes O(m · n · log(m · n)) time, and O(m · n) space for the seconds and the heap.
