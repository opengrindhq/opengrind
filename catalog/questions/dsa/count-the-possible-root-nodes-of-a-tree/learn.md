## Pattern

Rerooting: work out the answer for one root in full, then carry it over each edge to every other root.

## Key insight

Moving the root from p to its neighbor v turns only the edge between them round. So the count loses 1 if p → v was guessed, gains 1 if v → p was guessed, and nothing else changes.

## Questions that lead there

1. Show `question`. If node 0 is the root, who is the parent of each other node? Which guesses are correct?
2. How would you answer for every node with no cleverness at all? Show `every-root`, then step through it.
3. What does that cost with 100,000 nodes and 100,000 guesses?
4. Look at the rows for roots 0 and 1 in that table. Which parents differ?
5. Show `one-edge` with the first root. If the root moves to node 1, which arrows turn round? Then show the next root.
6. Why does every other arrow stay as it was?
7. Which guesses could change, then? Could one become correct?
8. So how do you get node 1's count from node 0's? Show `walk`, then step through it.
9. What happens when both directions of an edge were guessed? And when neither was?
10. In what order must you visit the nodes, so that the count you need is always ready?

## Traps

- **Taking away the lost guess but never adding the gained one.** Ask: "The guess says 1 is the parent of 0. Who is right once the root is 1?" Let them run `reversed-guess`.
- **Ignoring which end of a guess is the parent.** Ask: "Is 0 → 1 the same claim as 1 → 0?" Let them run `star-two-guesses`.
- **Counting roots with exactly k correct guesses.** Ask what "at least" asks for. Let them run `path-one-needed`.
- **Carrying the count from node 0 each time, not from the parent.** Ask: "Which root did you move from?" Let them run `chain-reversed`.
- **Walking with recursion.** Ask how deep a tree can go when it is one long line. Let them run `large-path-tree`.

## Prerequisites

- A tree kept as a list of neighbors for each node.
- Walking a tree outward from a node, and noting each node's parent.
- A hash set of pairs, which tells in constant time if it holds a pair.
