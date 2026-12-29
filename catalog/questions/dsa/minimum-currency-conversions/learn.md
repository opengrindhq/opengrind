## Pattern

Breadth-first search with a queue. Currencies are the places, and each rule is a one-way arrow between two of them.

## Key insight

Currencies leave the queue in order of how many conversions they took. So the first time the target is reached is also the fewest conversions.

## Questions that lead there

1. Show `question`. Which chains turn the source into the target here? Which one is shortest?
2. How would you find the shortest chain with no cleverness at all? What work would you repeat?
3. Which currencies can you reach with exactly one conversion? From those, which need two?
4. Say you finish every currency one conversion away before any that is two away. What do you know the first time a currency turns up?
5. How do you keep the currencies in that order while you work?
6. Show `search`, then step through it. When `CHF` leads to `SEK`, why does `SEK` keep its first count?
7. Look at the counts in the line, front to back. What do you notice at every step?
8. How do you find out that the target can't be reached?
9. Show `both-ways`, then step through it. Which of its steps does a rule allow?

## Traps

- **Using rules in both directions.** Ask: "Does a rule from dollars to euros give you dollars back?" Let them run `one-way-only`.
- **Following one chain to its end first.** It finds a way, not the shortest one. Let them run `example-4`, where it returns one conversion too many.
- **Forgetting that the source can be the target.** The source already has a count, so the search never reaches it again and returns -1. Let them run `same-currency`.
- **Adding a currency to the line again.** With loops in the rules, the line keeps growing. Let them run `long-chain`.
- **Reading every rule for every currency.** The answer stays right, but 17,575 currencies each read 100,000 rules. Let them run `long-chain`, and ask what could be worked out once, before the search.

## Prerequisites

- A queue, where the first in is the first out.
- A hash map from a key to a list of values.
- The idea of a directed graph: places joined by one-way arrows.
