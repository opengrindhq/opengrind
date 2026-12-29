A computer is running `n` processes, each with its own ID. Every process was started by one other process, its parent, except the top process, which has no parent. A process can have any number of children.

You are given two lists. `pid[i]` is the ID of a process, and `ppid[i]` is the ID of its parent. The top process has parent 0. The processes can come in any order, so a child may be listed before its parent.

Killing a process also kills all its children, their children, and so on, all the way down.

<figure data-figure="question"></figure>

Given the ID `kill`, return the IDs of all the processes that are killed, including `kill` itself, sorted from smallest to largest.

## Constraints

- `1 <= pid.length == ppid.length <= 100000`
- Every ID in `pid` is different, and between 1 and 10^9.
- Exactly one entry of `ppid` is 0. Every other entry is an ID in `pid`.
- Every other process is somewhere below the top process.
- `kill` is one of the IDs in `pid`.
