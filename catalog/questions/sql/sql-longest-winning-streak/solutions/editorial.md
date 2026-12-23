A darts league stores one row for each result of a player. For every player, we want the longest run of wins in a row, or 0 for a player who never wins.

<figure data-figure="results"></figure>

By eye this is easy, because we see where each colour starts and stops. The table holds no such colour. The hard part is to give every win a number that says which run it is in.

## Label each run with a break count

### See why one count is not enough

The first idea is to count each player's wins. That answers a different question.

<figure data-figure="total"></figure>

`GROUP BY` can only group by a value that is on the row. So we first make a value that every win of one run shares, and that no other run of the same player has.

### Count the results that end a run

Look at what stands between two runs: always at least one draw or loss. So we count those as we go down a player's matches.

A window function does this. It computes a value for each row from related rows, and it keeps every row. With `ORDER BY match_no` inside `OVER`, `SUM` becomes a running total: everything from the player's first match to this one.

<figure data-figure="labels"></figure>

We call the total `breaks`, because it is the number of breaks so far. It is only a label. What matters is that it stays the same inside a run and changes between runs.

### Keep the players apart

`PARTITION BY player` is what gives each player a separate count. Here is what happens without it.

<figure data-figure="shared-count"></figure>

Only a player's own results can end that player's run.

### Let a draw end a run

It is easy to read "ends a run" as "loses", and count losses only.

<figure data-figure="draw"></figure>

Testing `outcome <> 'W'` says exactly what the rule says: anything but a win ends the run.

### Use the match number only for order

Another common label comes from the match numbers themselves. Number each player's wins, and subtract that from `match_no`. It works while no numbers are missing. The first table is Mira from the example, and the second is Asha.

<figure data-figure="gap"></figure>

The running total never looks at how far apart two numbers are. It uses `match_no` only to put the rows in order.

### Measure each run

Now each win has its number, and the draws and losses can go. The filter must come after the count, in a later step of the query. The database applies `WHERE` before it computes window functions, so filtering in the same step would remove the very rows we count.

<figure data-figure="runs"></figure>

### Bring back the players with no wins

A player with no wins has no run, so no row. Taking the largest run straight from `runs` would lose that player. The answer must start from a list of all the players instead.

<figure data-figure="everyone"></figure>

Here is the whole query. Each `WITH` part is a named step that the next one reads.

```sql
WITH ordered AS (
  SELECT player, outcome,
         SUM(CASE WHEN outcome <> 'W' THEN 1 ELSE 0 END) OVER (
           PARTITION BY player ORDER BY match_no) AS breaks
  FROM league_matches
),
runs AS (
  SELECT player, breaks, COUNT(*) AS len
  FROM ordered
  WHERE outcome = 'W'
  GROUP BY player, breaks
),
players AS (
  SELECT DISTINCT player FROM league_matches
)
SELECT p.player AS player,
       COALESCE(MAX(r.len), 0) AS longest_win_streak
FROM players p
LEFT JOIN runs r ON r.player = p.player
GROUP BY p.player
ORDER BY p.player;
```

### In the interview

Say first what ends a run: a draw or a loss, and never a missing match number. Then say the plan in one line: number the runs, count each one, take the largest. This kind of problem is known as gaps and islands: each run is an island. Naming the label before writing any SQL shows that you see the problem.

Test it on small tables. Try a player who never wins, a draw between two wins, a gap in the match numbers, two runs of equal length, and an empty table. `outcome` is never `NULL` here. If it could be, `NULL <> 'W'` is not true, so the count would not move, and you would have to ask what a missing outcome means.

The query reads the matches in order of player and match. The primary key is an index in that order, so the database can read each player's matches without sorting. The running total then takes one pass. The list of players reads the table or its index once more.

A mid-level answer numbers the runs and keeps the players with no wins. A senior answer also says why the filter must wait, why a label from the match numbers fails, and what the index saves.

### Check yourself

- Why is a player's total number of wins not the answer?
- Why does the running count stay the same through a run, and what makes it go up?
- What goes wrong without `PARTITION BY player`?
- Which results are joined by mistake if only a loss moves the count?
- Why does a gap in `match_no` not change the count?
- Why must the filter on wins come after the window function?
- Which players are lost without the `LEFT JOIN`, and what does `COALESCE` do for them?
