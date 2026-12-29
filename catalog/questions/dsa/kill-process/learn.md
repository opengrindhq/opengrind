## Pattern

Turn a list of parents into lists of children with a hash map, then walk down the tree from one node with a stack.

## Key insight

The input says who each process's parent is, but killing goes from parent to child. Turn the links around once, and every step down is a single lookup.

## Questions that lead there

1. Show `question`. If process 5 is killed, who dies with it, and who keeps running? Why does 12 die?
2. The input gives each process's parent. How would you find the children of one process?
3. Each child can have children too. How do you keep track of the processes you still have to kill?
4. Show `search`, then step through it. How many entries did we read for each killed process? How many of them helped?
5. What happens with 100,000 processes in one long chain, when the top one is killed?
6. Every search reads the same list. What could you write down in one pass, so you never search again?
7. Show `group`, then step through it. Process 6 comes before its parent 4. Why is that no problem?
8. Show `walk`, then step through it. What does the walk do when a process has no list?
9. Why are 9 and 3 never touched? Does it matter which process comes off the pile first?
10. What is left to do before returning the killed processes?

## Traps

- **Killing only the direct children.** Ask: "Process 4 is dead now. What about the ones it started?" Let them run `chain-deep`.
- **One pass that kills any process whose parent is already dead.** Ask what happens when a child is listed before its parent. Let them run `chain-reversed`.
- **Forgetting to sort.** Ask in what order the processes came off the pile. Let them run `example-2`.
- **Searching the whole list for each killed process.** Ask how many entries that reads on a chain of 100,000. Let them run `deep-chain`.
- **Recursion that goes too deep.** Ask how many calls are open at once on a chain of 100,000. In Python, let them run `deep-chain`.

## Prerequisites

- A tree given as a list of parents.
- A hash map whose values are lists.
- A stack: the last one in is the first one out.
