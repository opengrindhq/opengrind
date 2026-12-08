## Try every squad

A squad is any non-empty group of players. For each group, check every pair: if a younger player has a strictly higher score than an older one, the group has a clash. Keep the largest total among the groups without one.

This is correct, but there are 2^n groups. It is only practical for a handful of players, so use it to check your ideas on small inputs.

## Build the best squad ending at each player

Sort the players by age, and by score within the same age. Now look at any clash-free squad in this order. Players of the same age are next to each other, and their scores rise, so they never break the rule. Across ages, the younger player comes first, and their score must not be higher than the older player's. So the whole squad is a chain of scores that never falls.

For each player in the sorted order, the best squad ending at that player is their score, plus the best squad ending at an earlier player whose score is no higher. If there is no such earlier player, the player stands alone. The answer is the largest value over all players.

Take the players `(age 1, score 2)`, `(age 1, score 9)`, `(age 2, score 4)`, in that sorted order:

| Player (age, score) | Best squad ending here | Earlier players it can follow |
|---|---|---|
| (1, 2) | 2 | none |
| (1, 9) | 9 + 2 = 11 | (1, 2), since 2 is no higher than 9 |
| (2, 4) | 4 + 2 = 6 | (1, 2) only, because 9 is higher than 4 |

The answer is 11: the two players aged 1 play together, and the player aged 2 would clash with the 9.

The quadratic scan over earlier players takes O(n²) time and O(n) space. With at most 1000 players that is about half a million steps. A Fenwick tree over the scores would make the same chain O(n log n), but it is not needed at this size.
