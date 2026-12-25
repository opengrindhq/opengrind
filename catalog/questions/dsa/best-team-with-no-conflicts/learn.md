## Pattern

Sort so that a new item only has to be checked against the last one chosen. Then keep, for each item, the best total of a choice that has it last, built from the totals of earlier items.

## Key insight

Put the players in order of age, and of score within an age. In a squad without a clash, the scores never fall along that order, so the last player has the highest score. A new player who scores at least that much clashes with nobody. So for each player, the best squad with them last is their score plus the highest best of an earlier player whose score is no higher. The answer is the highest of these.

## Questions that lead there

1. Show `question`. Which pairs of players clash here, and which pairs can share a squad?
2. Show `every-squad`, then step through it. Why does the last squad have no chance once the one before it has a clash?
3. How many squads would 20 players make? And 1,000?
4. Suppose the players join from youngest to oldest. What does a new player have to be checked against?
5. Two players have the same age. Which of them should stand first, and why?
6. In a squad without a clash, who has the highest score, going along that order? So how many checks does a new player need?
7. Two squads have the same last player. Which one would you keep?
8. Show `best-with-last`, then step through it. Before each step, ask which dots are in the box or on its edge, and what the new best will be.
9. Every player has a best now. Where is the answer, and why is it not always the last one in the order?

## Traps

- **Keeping players of the same age apart.** Ask whether the rule ever stops two players of one age. Show only-younger and step through it. Let them run `same-age-trap`.
- **Keeping equal scores apart.** Ask whether a player clashes with an older one who has the same score. Show only-lower and step through it. Let them run `equal-score-trap`.
- **Sorting by age alone.** Ask what happens when the higher of two scores of one age stands first. Let them run `same-age-all`.
- **Returning the last best.** Ask whether the oldest player has to be in the squad. Let them run `example-1`.

## Prerequisites

- Sorting by one value, then by another when the first is equal.
- Working out an answer for each item in a list from the answers of earlier items.
- Keeping the highest value seen so far.
