## Pattern

Maximum bipartite matching with augmenting paths: give each boy one search, let the search pass through taken girls to their partners, and flip the pairs along the route when it ends at a free girl.

## Key insight

A taken girl is not a dead end. If her partner can take another girl, she is free, and asking whether he can is the same question again.

## Questions that lead there

1. Show `question`. What stops two listed pairs from being formed together?
2. What is the simplest way to form pairs in one read of the list? Show `first-come`, then step through it.
3. Boys 3 and 4 got nobody. Which pair, formed too early, blocks boy 3?
4. Boy 1 has girl 1. Who else could he take? What is in the way?
5. So who has to move first? What question would you ask him?
6. Is that the same question you asked for boy 3? What does that suggest for the code?
7. Show `make-room`, and step to the free girl. Now count: how many old pairs end, and how many new ones form?
8. Will that count always come out one ahead? Why?
9. Step on to boy 4. Which boys did his search reach, and which girls do they know between them?
10. Could any other set of pairs give all of those boys a girl? What about girl 4?
11. How many times can one search read the same listed pair, if each girl is asked once?

## Traps

- **Never undoing a pair.** Ask: "Boy 1 took girl 1. Was she his only choice?" Let them run `greedy-trap`.
- **Keeping one list of asked girls for all the turns.** Ask: "Who marked girl 1, and in whose turn? Can boy 3 still ask for her?" Let them run `example-4`.
- **No list of asked girls at all.** Ask: "Boy 1 is asked to move, and the only girl he knows is the one he has. What does he ask next?" Let them run `example-2`.
- **Returning the smaller of the two counts.** Ask: "Does a free girl always have a boy who can reach her?" Let them run `example-1`.

## Prerequisites

- Adjacency lists for a graph.
- Depth-first search written as a function that calls itself.
