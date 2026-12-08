## Track the depth

The names of the folders never matter. Only the depth does: how many folders below the main folder the user is right now. The answer is that depth at the end, because each step back up undoes one step down.

Keep a single counter, starting at zero. Go through the logs in order:

- A name such as `x1/` moves one folder deeper, so add one.
- `./` stays where it is, so do nothing.
- `../` moves up, so subtract one. If the counter is already zero, the user is in the main folder, and the move does nothing, so keep it at zero.

Take `x1/`, `x2/`, `x3/`, `../`, `./`, `y/`. The counter goes 1, 2, 3, then 2 after the up move, stays at 2 for the stay-put move, and ends at 3 after `y/`. The answer is 3.

The loop reads each log once, so the work is O(n) time, where n is the number of logs. Only the counter is kept, so the extra space is O(1).
