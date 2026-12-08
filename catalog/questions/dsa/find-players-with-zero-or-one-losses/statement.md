Each match is a pair `[winner, loser]`: the first player beat the second. No pair appears twice, though one player can win and lose several matches.

Return two lists:

- the players who have never lost a match, in increasing order;
- the players who have lost exactly one match, in increasing order.

Only players who took part in at least one match count. Either list may be empty.

## Constraints

- `1 <= matches.length <= 10^5`
- `matches[i].length == 2`
- `1 <= winner, loser <= 10^5`
- In every match, the winner and the loser are different players.
- Each `[winner, loser]` pair appears at most once.
