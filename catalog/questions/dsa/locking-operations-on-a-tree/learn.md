## Pattern

A tree stored as a parent list and a children list, so one operation can walk up to the root and down through everything below a node.

## Key insight

Lock and unlock need only the node's owner. An upgrade needs two walks: up the parents to look for a locked ancestor, and down through every descendant to note the locked ones. The notes both answer the question and say what to unlock. Nothing changes until every check has passed.

## Questions that lead there

1. Show `question`. Which node is locked before the upgrade, and which one after it?
2. What is the least you must remember about a node to answer `lock` and `unlock`?
3. Is a yes or no per node enough? What does `unlock` need to know?
4. Show `owners`, then step through it. Two upgrades are refused. What is the reason each time?
5. How do you find every ancestor of a node with the list you were given?
6. Can that same list take you down to the descendants? What would you build once, at the start?
7. A node below is free. Can you stop looking under it? What if it is locked?
8. Show `up-then-down`, then step through the first upgrade. When does the first owner change, and what is known by then?
9. Step through the other two upgrades. Which of the three needs fails each time, and what does the first of them never look at?
10. Show `never-looks-up`. Which rule does the last call break?
11. How many nodes can one upgrade look at? Is that fast enough for 2000 calls?

## Traps

- **Never looking up.** Ask what happens when a node above is locked. Let them run `locked-ancestor-trap`.
- **Looking only at the parent.** Ask whether a locked grandparent matters. Let them run `example-4`.
- **Looking only at the children.** Ask where the locked node sits in a long chain. Let them run `deep-chain-upgrade`.
- **Stopping at the first locked node on the way down.** Ask what may sit below it. Let them run `example-4`.
- **Unlocking during the walk, before the climb.** Ask what a refused upgrade leaves behind. Let them run `example-4`.
- **Letting any user unlock.** Ask what must be stored besides locked or not. Let them run `wrong-user-unlock`.

## Prerequisites

- A tree given as a list of parents.
- Visiting every node below a given node, with a stack.
- Writing a class that keeps state between calls.
