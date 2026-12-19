## Pattern

A depth-first search with a map from each original node to its copy.

## Key insight

Links go both ways, so the walk keeps coming back to nodes it has already copied. Put each copy in the map before following its links, and a call that comes back finds the copy and stops.

## Questions that lead there

1. Show `question`. What does the copy of one node need, besides its value?
2. Start at 5 and follow a link to 6. Where does a link from 6 lead?
3. So what must the walk remember, to stop going round? Show `walk-list`, then step through it.
4. How do you find the copy of a neighbour once every copy exists? How long does that take?
5. What could hand you a node's copy in one step, instead of a scan?
6. If that map gives you copies at once, do you still need a second pass to link them?
7. When should a copy go into the map: before its links are followed, or after? Show `copy-walk`, then step through it, and stop at the call for 5 under 6.
8. How many calls are there in all, and how many copies?

## Traps

- **Storing the copy after its links.** Ask: "When the walk comes back to this node through a neighbour, what does the map tell it?" Let them run `five-cycle`.
- **Copying only the first neighbours.** Ask: "Which nodes does your copy reach?" Let them run `chain-trap`.

## Prerequisites

- A graph stored as nodes with neighbour lists.
- Depth-first search, written as a function that calls itself.
- A map keyed by an object, such as a node.
