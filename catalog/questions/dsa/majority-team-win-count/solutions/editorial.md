## Cancel wins in pairs

The wins of the two teams are mixed together, so you can't see at a glance who has more.

By hand, you might strike out one win of each team at a time. Each strike takes one win from both sides, so the lead stays the same. When one team has nothing left to strike, the other team has won more games.

In code, each win of Team A looks for a win of Team B that is not cancelled yet. It starts at the first game and stops at the first one it finds. If it finds none, Team A has a win left over and the answer is `A`. If every A win finds a partner, Team B has the extra wins, because the teams never tie.

The picture below runs this on the third example. Watch the grid under the games. It shows every game each search looks at.

<figure data-figure="cancel"></figure>

The answer is right, but the searches repeat each other. Every A win walks past the games that earlier searches already walked past.

With 100,000 games, close to half of them won by each team, that is billions of looks. This is O(n²) time. It also takes O(n) space to remember which wins are cancelled.

## Count both teams in one pass

It never mattered which B win cancels which A win. Only the number of wins on each side decides what is left over. So we don't need to find partners. We need two numbers.

Keep one total for each team, both starting at 0. Read the games once. A game won by A adds 1 to Team A's total, and any other game adds 1 to Team B's. At the end, return the team with the larger total.

The picture below runs this on the same games. Watch the two rows grow. At the end, the cells where both rows are filled are the pairs we struck out before. The part that sticks out is the lead.

<figure data-figure="tally"></figure>

### Why it's correct

Every game has exactly one winner, so it adds 1 to exactly one total. After the last game, each total is that team's number of wins. The teams never tie, so one total is always larger.

The totals must cover every game before you compare them. On `["A", "A", "B"]`, the last game went to B, but A won more games. On `["A", "A", "B", "B", "B", "B"]`, Team A leads by two after two games and still loses. A lead is only final when the games left can't overturn it.

### Cost

Each game is read once and costs one addition, so this is O(n) time. Only two totals are stored, whatever the number of games, so it is O(1) space.
