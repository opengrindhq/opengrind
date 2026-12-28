## Pattern

Reachability in an undirected graph, then a sort. Movies are nodes and similar pairs are links. Walk outward from the target, then rank what the walk found.

## Key insight

Similarity carries through chains, so the similar movies are exactly those the target can reach by following links. Mark each movie the first time you meet it, and each one's links need following only once.

## Questions that lead there

1. Show `question`. Which movies are paired with movie 3 itself?
2. Is movie 0 similar to movie 3? How do you know?
3. What happens if you keep only the movies paired with the target? Show `direct`, then step through it.
4. You have found movie 5. What does it tell you that movie 3 alone did not?
5. Which movies do you still have to follow links from, and where would you write them down? Show `walk` at its start.
6. Step through `walk`. What should happen when a link leads to a movie already marked?
7. The stack is empty, and movies 2 and 4 are not marked. How do we know they are not similar?
8. Movie 2 has the highest rating. Why is it not in the answer?
9. Two of the movies found have the same rating. Which goes first? Show `rank`, then step through it.
10. How many times can a movie go on the stack? How many times is a link looked at?

## Traps

- **Keeping only direct links.** Ask: "Is a movie two links away similar?" Let them run `deep-path`.
- **Putting the target in its own answer.** Ask what a link back to the target does. Let them run `four-cycle`.
- **Storing each link one way only.** Ask whether you can get from movie 0 to movie 1 when the pair is written 1, 0. Let them run `single-link`.
- **Not marking movies.** Ask what happens when links lead round in a loop. Let them run `cycle-with-island`.
- **Stopping once enough movies are found.** Ask whether the walk meets the best movies first. Let them run `unsorted-chain`.
- **Sorting by rating alone.** Ask what decides between equal ratings. Let them run `zero-ties`.

## Prerequisites

- Graphs as lists of neighbours.
- A stack, and a list of true and false values to mark what has been seen.
- Sorting by two things: rating first, then number.
