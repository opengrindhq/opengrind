## Pattern

Trim a tree down to the part that matters, then use its longest path, found with two breadth-first searches.

## Key insight

After trimming, any walk must cross every edge left. Only the edges between its two ends can be crossed once, so the ends should be as far apart as possible.

## Questions that lead there

1. Show `question`. Fix a start. Which edges must the walk cross, and which can it ignore?
2. If you had to come back to the start, how many times would you cross each of those edges?
3. You don't have to come back. Which coin should you visit last, and what does that save? Show `every-start`, then step through it.
4. What does trying every start cost for 100,000 nodes?
5. A leaf holds no coin. Is it ever worth going there? Show `trim`, then step through it. Ask why node 6 goes and node 4 stays.
6. When trimming stops, what does every leaf hold? What does that say about each edge left?
7. Which edges can be crossed only once? Show `once-or-twice`, one walk at a time.
8. So where should the walk start and stop?
9. How do you find the longest path without trying every pair? Show `two-walks`, then step through it.
10. Now put the two numbers together. What is the answer?

## Traps

- **Doubling every edge.** Ask: "Do you have to walk back?" Let them run `path-ends`.
- **Trimming only the first leaves.** Taking one off can leave its neighbour as a new leaf without a coin. Let them run `example-4`.
- **Measuring the longest path in the whole tree.** It may run through parts the walk never visits. Let them run `long-path`.
- **Searching only once.** The first search may start in the middle of the longest path. Let them run `star-all-coins`.
- **Forgetting the tree with no coins.** Trimming then takes everything off, and nothing is left to search. Let them run `no-coins`.

## Prerequisites

- A tree stored as lists of neighbours.
- Breadth-first search.
- Counting the links of each node.
