## Try every squad

Whether a player can join depends on everyone already in the squad. The highest scorer may shut out several others, so you can't pick one player at a time by score.

The simplest way is to try every squad. Check each pair in it for a clash, and keep the highest total among the squads without one. The picture below does this for the first example.

<figure data-figure="every-squad"></figure>

This is correct, but each new player doubles the number of squads. For 20 players that is about a million squads, and for 1,000 it would never finish. The time is O(2ⁿ · n²), since a squad has up to n² pairs to check. The space is O(n), for the squad being checked.

## Sort by age, then build on earlier squads

Put the players in order first: youngest first, and for the same age, lower score first. Now build a squad from left to right in that order.

The insight is that **a new player only has to be checked against the last player in the squad**. In a squad without a clash, the scores never fall along this order, so the last player has the highest score. If the new player scores at least that much, they outscore or equal everyone in it. They are also at least as old as everyone, so nobody clashes.

So the last player is all we need to know about a squad. For each player, keep one number, `best`: the highest total of a squad in which this player is last. To work it out, look at every earlier player whose score is no higher. Take the highest `best` among them, and add this player's score. If there is none, the player stands alone.

The picture below runs this on the second example. Watch the shaded box: a dot inside it, or on its edge, can share a squad with the purple player.

<figure data-figure="best-with-last"></figure>

### Why it is right

Every squad has a last player, so the best squad is counted when that player's turn comes. Take that player away, and what is left must be the best squad for its new last player. Otherwise we could swap in a better one. So the highest `best` is the answer.

This is dynamic programming: each `best` is built from earlier ones.

### The traps

A clash needs a strictly younger player and a strictly higher score. Making the check too strict loses squads that are allowed. The rule in the first picture below keeps players of the same age apart.

<figure data-figure="only-younger"></figure>

The next rule keeps equal scores apart.

<figure data-figure="only-lower"></figure>

The sort matters too. Sorted by age alone, players of the same age can stand with a higher score first. On scores `[3, 8, 1]`, all aged 5, that gives 11, but all three can play, for 12.

### The cost

Sorting takes O(n log n) time. Then each player looks at every earlier one, which takes O(n²) in all. For 1,000 players that is about half a million checks. The space is O(n), for the order and `best`.
