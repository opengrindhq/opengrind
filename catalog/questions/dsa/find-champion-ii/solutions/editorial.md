## Scan the edges for each team

Finding a team that nobody beats is not hard. The catch is that there may be more than one, and then the answer is `-1`. So look for every unbeaten team, not just the first.

Start with one team. It is beaten if some edge names it as the weaker team, and unbeaten if no edge does. So go through the edges once for each team, and count the teams that pass.

<figure data-figure="scan"></figure>

If the count is 1, that team is the champion. Otherwise return `-1`.

This is correct, but it goes back to the same edges for every team. For `n` teams and `m` edges it is O(n · m) time and O(1) extra space. At the limits, 100 teams and 4,950 edges, that is at most about half a million looks at an edge. That is fast enough here.

## Mark the weaker team of every edge

An edge settles something about one of its teams: the weaker team is beaten, for good. So we never need to come back to an edge. Read it once, mark its weaker team, and move on.

Watch which teams get a cross in the picture below, and which one never does.

<figure data-figure="mark"></figure>

Three of the six edges changed nothing. A mark only says whether a team has ever been beaten, and once is enough.

Now go through the teams once and count the ones with no mark.

<figure data-figure="count"></figure>

The number of edges that point at a team is called its in-degree. An unbeaten team is one whose in-degree is 0.

### Why it's correct

A team gets a mark exactly when some edge names it as the weaker team. So the teams with no mark are exactly the unbeaten ones, and the count is the number of them.

The count is never 0. Take any beaten team and step to a team that beats it, then to one that beats that, and so on. Each new team is stronger than all the teams before it, so none comes twice and the steps must end. They can only end at an unbeaten team.

### Count them all

It is tempting to return the first unbeaten team. The picture below shows why that fails. It has three teams, and the only edge is from 0 to 2.

<figure data-figure="two-left"></figure>

Two teams are unbeaten, so the answer is `-1`. Returning early would give 0. Team 1 also shows that a team in no edge at all still counts, so check every team from `0` to `n - 1`.

With no edges, every team is unbeaten. The answer is then `-1`, unless there is only one team: it is the champion.

### Mark the right end

The other slip is to mark the first number of each edge instead of the second.

<figure data-figure="flipped"></figure>

That rules out every team that beats another. What is left is the team that beats nobody.

### Cost

Each edge is read once and each team is checked once, so the time is O(n + m). The marks take O(n) space, one for each team.
