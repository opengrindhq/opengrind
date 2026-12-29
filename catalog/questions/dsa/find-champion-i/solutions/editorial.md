## Check every team

Any team might be the champion, and one cell of the grid compares only two of them.

Start from the definition: nobody is stronger than the champion. The results against team `t` all sit in column `t`. A `1` in row `i` of that column means team `i` is stronger. So the champion is the team whose column has no `1`.

The picture below runs this on the second example, one team per step. The cells read are tinted, and a red cell is a stronger team.

<figure data-figure="check-each"></figure>

It is correct, because it checks the definition itself. We can stop a column at its first `1`, but some columns are long. When each team is stronger than all those before it, 100 teams take 5,149 reads. That is O(n²) time and O(1) space.

Look at what each red cell told us. It put one team out, and it also named a stronger team. We ignored that name and went on to the next column.

## Keep the strongest team seen so far

Compare any two teams. The weaker one can't be the champion, because somebody is stronger than it. So **one cell always rules one team out**, whichever way the result goes.

Start with team 0 as the candidate and go through the others in order. For each next team, read its row at the candidate's column.

- **1.** The next team is stronger. The candidate is out, and the next team takes its place.
- **0.** The candidate is stronger. The next team is out, and the candidate stays.

The picture below runs this on the same example. Watch one team get crossed out in every step.

<figure data-figure="one-out"></figure>

Three cells ruled out three of the four teams. Dropping one possibility with every question is called elimination.

### Why it's correct

A team is dropped only when a cell shows a stronger one, so the champion is never dropped. The walk drops `n - 1` teams, so one is left. The results never contradict each other, so a champion always exists. The team left must be it.

We never read all of its results, and we don't need to. In the example, team 3 is only ever compared with team 1. But team 1 is stronger than teams 0 and 2, so team 3 is too.

The order of the two indices matters. `grid[team][champion]` asks whether the next team is stronger. Swap them, and the walk moves to the weaker team every time. On the hidden test `chain-of-four`, that returns team 3, the weakest. The answer is team 0.

### Cost

Each team after the first costs one read, so `n - 1` cells are read: 99 for 100 teams. That is O(n) time, though the grid holds n² cells. Only the candidate is stored, so it takes O(1) space.
