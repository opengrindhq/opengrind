## Pattern

Filter, then take the top k. One pass over the links collects the linked movies, and a sort with a tie rule puts the best ones first.

## Key insight

One look at a link tells us everything it can say. If the target is at one end, the other end is a linked movie. So read each link once, and order only what was collected.

## Questions that lead there

1. Show `question`. Which movies are linked to movie 0? Is movie 5 one of them?
2. How would you find the answer with no cleverness at all?
3. Say you take the movies from the best down, and search all the links for each one. How many links could you read at the limits?
4. What can a single link tell you? When does it tell you nothing?
5. In the link 1 and 5, neither end is the target. What do you do with it? Show `collect`, then step through it.
6. What if a link lists the target second?
7. You have movies 1, 2, 3 and 4. What order do you need them in?
8. Movies 1 and 4 have the same rating, and there is one place left. Who gets it? Show `rank`, then step through it.
9. Why is it safe to drop everything after the first k?
10. What would the answer depend on if you forgot the ids? Show `ties`, then step through it.
11. What does each part cost, when one movie is linked to all the others?

## Traps

- **Sorting by rating alone.** Ask what decides between two equal ratings. Let them run `tie-by-edge-order`, then show the picture of the wrong idea.
- **Checking only the first id of a link.** Ask: "Can the target be written second?" Let them run `single-link`.
- **Counting movies two links away.** Ask whether movie 3 shares a link with the target. Let them run `friends-of-friends-trap`.
- **Sorting the lowest rating first.** Ask which movie should come first. Let them run `max-rating`.
- **Expecting at least k linked movies.** Ask what happens when k is 10 and there are only four. Let them run `k-larger-than-links`.

## Prerequisites

- Looping over a list of pairs.
- Sorting by two things: rating first, then id.
