## Pattern

Breadth-first search in rounds, with a limit on the rounds. A movie links everyone in it, so the search goes from actors to movies and back to actors.

## Key insight

Each round reaches everyone exactly one step further, so the first time we reach an actor is by a shortest route. Opening a movie reaches its whole cast, so no movie needs opening twice.

## Questions that lead there

1. Show `question`. How do you get from the green actor to the purple one? How many steps is that?
2. What if you tried every chain of up to six movies? With 100 co-stars each, how many chains is that?
3. Who is exactly one step from the start? Once you know them, how do you find everyone at two steps?
4. Given an actor, how do you find their movies without reading the whole list each time?
5. Show `open-once`, then step through it. At a crossed-out movie, why can't there be anyone new?
6. How many times is each name read, over the whole run?
7. Show `six-rounds`, then step through it. What does one round stand for? When do you give up?
8. In that picture, what would the answer be for gus instead of hal?
9. What if you followed one route to its end before trying another? Show `long-way`, then step through it. What went wrong at gus?

## Traps

- **Stopping one round early.** Ask whether a pair exactly six steps apart counts. Let them run `exactly-six`.
- **Forgetting the limit.** Ask what the search returns for two actors nine steps apart. Let them run `reversed-chain`.
- **Following one route to its end first.** Ask whether the first route found to an actor is always the shortest. Let them run `long-way-first`.
- **Adding new actors to the list being walked.** One round then runs on through every step, and the count means nothing. Let them run `example-1`.
- **Forgetting that both names can be the same.** The start is marked as reached, but the search only checks people it finds in movies. Ask what happens when that actor is in no movie at all.
- **Opening a movie again for each of its actors.** The answer stays right. Ask how many names are read when 100 actors share one movie.

## Prerequisites

- A hash map from a key to a list of values.
- Breadth-first search on a graph, and why it finds the fewest steps.
- Marking what was visited, so nothing is handled twice.
