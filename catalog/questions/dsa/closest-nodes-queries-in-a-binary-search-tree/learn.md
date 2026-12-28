## Pattern

Turn a search tree into a sorted row once, then answer each query with binary search.

## Key insight

Reading the left side, then the node, then the right side gives the values from smallest to largest. In that row, the values at or below a query end at one edge, and halving finds the edge in about log n looks.

## Questions that lead there

1. Show `question`. For the query 5, which two values are the closest on each side? What about 1, and 15?
2. How would you answer one query with no cleverness? Show `scan`, then step through it. What does the second query do again?
3. How many looks is that for 100,000 values and 100,000 queries?
4. You could walk down the tree for each query instead. What if the tree is one long chain?
5. How should the values be laid out so that a query is quick to answer?
6. Where in the tree is the smallest value? Which one comes after it? Show `smallest-first`, then step through it.
7. Why is no sort needed at the end?
8. The query is 6 and the middle value is 7. What do you know about everything after it? Show `halve`, then step through the first search.
9. 6 is in the tree. Why does the second search have to treat it differently? Step through the rest of `halve`.
10. What happens when no value is at or above the query? Show `each-query`, then step through it.
11. What goes wrong if an equal value counts on one side only? Show `equal-skipped`, then step through it.

## Traps

- **An equal value counts on one side only.** Ask: "The query is in the tree. What should both numbers be?" Let them run `exact-hit-small`.
- **One search for both answers.** Taking the value just after lower as upper is wrong when the query is in the tree. Let them run `exact-hit-root`.
- **Reading past the start of the list.** With no value at or below the query, position count - 1 is -1. In Python that reads the last value, with no error. Let them run `two-nodes-below`.
- **Walking down the tree for every query.** Ask: "How deep can this tree be?" It gives right answers but is far too slow on `deep-chain`.
- **Reading the tree with recursion.** Ask how many calls are open at once on a chain of 100,000 nodes. A list used as the stack avoids it.

## Prerequisites

- The order of a binary search tree: smaller on the left, larger on the right.
- Binary search on a sorted list.
- A stack: the last item put on is the first taken off.
