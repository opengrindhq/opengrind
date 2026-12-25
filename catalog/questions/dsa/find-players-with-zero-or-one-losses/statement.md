You are given a list `matches`. Each match is a pair `[winner, loser]`: the first player beat the second. Players are identified by number.

<figure data-figure="question"></figure>

Return a list of two lists:

- first, the players who have never lost a match;
- second, the players who have lost exactly one match.

Put each list in increasing order. Include only players who appear in at least one match. If no player fits a list, leave that list empty.

No pair `[winner, loser]` appears twice. The same two players can meet again only with the result reversed.

## Constraints

- `1 <= matches.length <= 10^5`
- `matches[i].length == 2`
- `1 <= winner, loser <= 10^5`
- `winner != loser` in every match.
