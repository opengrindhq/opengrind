## Search the whole list for each killed process

Killing a process kills its children, and then their children. But the input points the wrong way. It tells us each process's parent, and we need its children.

We can still find them. The children of process 2 are the entries whose parent is 2, so read the whole parent list and pick those out.

Each child we find can have children of its own. So keep a pile of processes still to kill, starting with `kill`. Take one off, kill it, find its children, and put them on the pile. Stop when the pile is empty.

The picture below kills process 2 in the last example. The grid gets one row for each killed process. Watch how many cells are read, and how few of them match.

<figure data-figure="search"></figure>

This finds every process that must die. But it reads the whole list once for each of them. If 100,000 processes form one long chain and we kill the top one, that is 100,000 × 100,000 = 10 billion entries read. The time is O(n²). The space is O(n), for the pile and the list of killed processes.

## Group the children first, then walk down

Every one of those searches reads the same list, which never changes. So read it once, and write down the children of every process as we go.

Use a hash map, which finds the value stored for a key in one step on average. Here the key is a parent, and the value is the list of its children. The picture below fills it in one pass. Process 6 comes before its parent 4, and that does no harm: it waits in the list of 4 until we ask for it.

<figure data-figure="group"></figure>

Now the killing is the same as before, with one change. To find the children of a process, look up its list. The picture below shows it on the same example. Watch the right side of the tree: 9 and 3 are never touched.

<figure data-figure="walk"></figure>

A pile where the last one in is the first one out is called a stack. Going down one branch before coming back for the next is a depth-first search. A queue works here too, because the order of killing doesn't matter. The answer is sorted at the end anyway.

### Why it's correct

A process goes on the pile only when its parent is killed, so nothing is killed by mistake. Everything on the pile is taken off sooner or later, and its children are added then. So the killing reaches every level below `kill`. Each process has one parent, so none is added twice.

Three near misses fail:

- **Killing only the direct children.** On `chain-deep`, this returns 3 and 4, and leaves 5 and 6 running.
- **Reading the lists once and killing any process whose parent is already dead.** This skips the map, but it needs every parent to come before its children. On `chain-reversed`, 5 and 6 are read before 4 dies, so they survive.
- **Returning the processes in the order they were killed.** In the pictures, that order is 2, 7, 4, 6. The answer must be sorted.

The walk can also be a function that calls itself for each child. In Python, that runs out of call stack on `deep-chain`, where the processes are 100,000 levels deep. The pile has no such limit.

### Cost

Grouping reads each entry once, and the walk takes each killed process once. That part is O(n) on average. If `k` processes are killed, sorting them takes O(k log k). At worst all `n` are killed, so the total is O(n log n). The lists of children, the pile and the answer take O(n) space.
