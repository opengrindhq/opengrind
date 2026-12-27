## Pattern

Topological sort on part of a graph: first walk from the target to find what it needs, then keep building whatever waits for nothing.

## Key insight

Only packages reached from the target matter. Count what each of those still waits for. Building a package lowers the count of only the packages that need it, and a count of zero means ready. If some are never ready, each waits for another one left, so there is a cycle.

## Questions that lead there

1. Show `question`. Which packages must be built to get package 6, and how do the arrows tell you?
2. Packages 3 and 5 need each other. Does that stop us from building 6?
3. How would you find everything the target needs, without missing a package three arrows away? Show `collect`, then step through it. Before each step, ask what joins the list.
4. Package 1 is needed by both 6 and 4. What would go wrong if it joined the list twice?
5. Now we have the list. Which of those packages could be built right now?
6. When you build one package, which others could become ready? Which ones can't have changed?
7. What is the least you must remember about each package to know when it is ready?
8. Show `build`, then step through it. Before each step, ask which counts drop and which package becomes ready.
9. When package 4 is built, why is package 5 skipped?
10. What happens when two needed packages need each other? Show `stuck`, then step through it.
11. At the end of `stuck`, the order holds one package. What should the code return, and how does it know?

## Traps

- **Returning the partial order.** Ask: "What comes back when some packages never get their turn?" Let them run `cycle-reachable`.
- **Following only direct needs.** Ask: "Package 0 needs 1. What does 1 need?" Let them run `example-1`.
- **Ordering every package, not only the needed ones.** Ask: "There is a cycle, but does the target need it?" Let them run `cycle-elsewhere`.
- **Comparing the length of the order with the number of all packages.** Ask: "How many packages were we meant to build?" Let them run `example-4`.
- **Making a package ready every time its count drops, not only at zero.** Ask: "Package 4 needs both 2 and 1. Is one of them enough?" Let them run `example-4`.
- **Reading a pair backwards.** Ask: "In `[a, b]`, which package is built first?" Let them run `example-1`.
- **Counting a repeated pair twice but crossing it off once.** Ask: "The pair is listed twice. How much must the count drop?" Let them run `repeated-edges`.

## Prerequisites

- Graphs with arrows, stored as a list of neighbours for each node.
- Walking a graph from one node with a stack and a set of the nodes already seen.
