## Pattern

Search in rounds, so every word is reached first at its shortest depth, and keep enough history to rebuild every route that got there.

## Key insight

A word first reached in some round is on a shortest chain at exactly that depth. Words from the same round are equally short, so a word can have several parents, all from the round before.

## Questions that lead there

1. How would you find just one chain from the begin word to the end word?
2. Can a word lie on more than one shortest chain? Give an example.
3. When a search reaches a word that was already reached, when is it a shorter route, and when is it a tie?
4. What must a word remember so that you can rebuild every route to the end word later?
5. If you walk back from the end word, how do you know when you have reached the start?
6. What would go wrong if words from the same round could be parents of each other?

## Traps

- **Keeping one route.** Ask: "Can a word lie on two chains of the same length?" Let them run `diamond`.
- **Keeping longer chains.** Ask: "Is every chain the search finds the same length?" Let them run `detour-trap`.
- **Same-round neighbours.** Ask whether two words reached in the same round can be parents of each other. Let them run `same-round-neighbours`.
- **Missing end word.** Ask: "Must the end word be on the list?" Let them run `end-missing`.

## Prerequisites

- Breadth-first search with a queue or with rounds.
- Dictionaries and sets for fast lookup, and building a new string with one letter changed.
