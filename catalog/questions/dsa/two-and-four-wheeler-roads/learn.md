## Pattern

Union-find on several maps at once: count the groups on each, then count the roads both maps can share.

## Key insight

Each kind of vehicle needs `n - 1` roads that join groups. A type 3 road that joins two groups of type 3 roads does that job for both kinds. So keep as many of those as possible, and count each one once.

## Questions that lead there

1. Show `question`. Which roads can a two-wheeler use? Which can a four-wheeler use?
2. Think of one kind of vehicle only. With `n` cities and no roads, how many groups are there? What does one road do to that number?
3. When does a road change nothing? So how many roads does one kind need?
4. Do we just add up both kinds? Show `two-full-trees`, then step through it. Which roads did it count twice?
5. Which roads can do two jobs? Show `one-road-two-maps`, then step through it. How many maps does each road land on?
6. A plan works, but it skipped a type 3 road that would join two groups. Show `swap` up to the plan, then add the road. What can we drop from each map?
7. Type 3 roads alone leave some groups. How many of those roads did useful work?
8. Show `count`, then step through it. Why do we take the shared roads off once?
9. What if one kind can't reach a city even with every road kept? Show `cut-off`, then step through it.
10. How would the code tell quickly that two cities are in one group?

## Traps

- **Adding up `n - 1` roads for each kind.** Ask whether one type 3 road can count for both kinds. Let them run `all-type3-k4`: the answer is 3, not 0.
- **Skipping the check.** Ask what the sum says when a city can't be reached. Let them run `unreachable-path`: the answer is -1, but the sum gives -2.
- **Keeping roads in list order on one pass.** Ask what happens when a type 3 road comes last. Let them run `shared-roads-trap`: keeping every road that helps someone keeps 4 roads and answers 1. The right answer is 2.

## Prerequisites

- Groups of linked cities in a graph (connected components).
- Union-find with short walks to the root, at least informally.
