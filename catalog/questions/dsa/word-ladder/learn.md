## Pattern

Shortest path in an unweighted graph, where the graph is never built up front: each word's neighbours come from one-letter changes.

## Key insight

Every move costs the same, so searching in rounds finds the shortest ladder first. A word needs to be queued only once, because the first time it is reached is the shortest way to reach it.

## Questions that lead there

1. If every move costs the same, which word should you look at next?
2. How many words are one letter away from a given word, at most?
3. Why does the first time you reach a word count as its shortest?
4. What should happen to a word once it has been queued?
5. How would the search show that the end word cannot be reached?

## Traps

- **Ending on an unlisted word.** Ask whether the last word has to come from the list. Let them run `end-not-listed`.
- **Taking the first chain you find.** Ask whether the first route to the end is the shortest one. Let them run `detour-trap`.
- **Counting only changes.** Ask whether a ladder of two words needs one move or two words. Let them run `one-step-single-word`.

## Prerequisites

- Graphs as nodes and links.
- Breadth-first search and a queue.
- Hash sets for fast membership checks.
