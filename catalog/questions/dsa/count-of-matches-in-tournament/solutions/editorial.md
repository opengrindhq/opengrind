## Simulate the rounds

Play the cup one round at a time. An even count of teams plays half as many matches as there are teams, and half of them move on. An odd count leaves one team with a bye. The other teams are paired off, and the bye team moves on as well, so the next round has half of the rest plus one.

Keep a running total of the matches. Stop when one team is left.

On `n = 11`, the second example's cup goes 11 → 6 → 3 → 2 → 1, with matches 5, 3, 1 and 1. The total is 10.

The count halves each round, so there are about log n rounds, each with constant work. The answer is correct, but the rounds are only a detour.

## Count the teams that leave

Every match ends with one team going home. The champion is the only team that never goes home, so with `n` teams there must be `n - 1` matches.

Check it on `n = 11`: 11 teams, and 10 must go home. The rounds play 5, 3, 1 and 1 matches, which is 10 matches. The same answer, found without any rounds.

This takes constant time and constant space: one subtraction.
