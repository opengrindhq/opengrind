## Pattern

Sort first, then a chain where each choice depends on the best chain ending at an earlier item.

## Key insight

Sort the players by age, and by score within an age. Then a clash-free squad is a chain in that order where every score is at least the score before it. Players of the same age sit next to each other in the order, and their scores already rise, so they never break the chain. For each player, the best squad ending there is their score plus the best earlier squad whose last score is no higher. The answer is the best of those.

## Questions that lead there

1. Take just two players of different ages. When can they share a squad?
2. Take two players of the same age. Does the rule ever stop them from sharing a squad?
3. Sort by age. Which earlier players must a new player be checked against?
4. For one player, how do you pick the best squad that can come before them?
5. What does a tie in score do to the clash rule?
6. What is the answer, once every player has a best squad ending at them?

## Traps

- **Treating same-age players as clashing.** Ask: "Can two players of the same age be on one squad? What does the rule say?" Let them run `same-age-trap`.
- **Rejecting equal scores.** Ask: "Does a player with the same score as an older one clash with them?" Let them run `equal-score-trap`.

## Prerequisites

- Sorting by more than one key.
- Dynamic programming over a list, where each entry uses the entries before it.
- A running maximum over earlier results.
