A football league stores one row for each match. We want its table: one row for each team, with its matches, points and goals.

This small league is the example we follow. Four teams have played five matches.

<figure data-figure="fixtures-table"></figure>

Adding up a team's results is easy once they sit together. The hard part is getting them there: every row belongs to two teams, and `GROUP BY` puts a row in only one group.

## One row per team per match, then total

### Step 1: see what one column misses

The obvious first try groups the matches by `home_team`. Compare it with the totals we want.

<figure data-figure="home-only"></figure>

A smaller version of this mistake adds up both kinds of match, but takes its list of teams from `home_team`. The other three teams come out right, and Stoat is still missing. So the list of teams must come from both columns too.

### Step 2: write each match twice

A match has two results, one for each team. We give each result its own row, with the team's own goals in `scored` and the other side's in `conceded`. That takes two reads of the table.

<figure data-figure="two-halves"></figure>

The second read swaps the goal columns as well as the team. Forget that swap, and Lynx is credited with the goals that Bison scored.

### Step 3: stack the two halves

Now put both halves in one list. SQL has two ways to do it. `UNION` removes repeated rows, and `UNION ALL` keeps every row.

<figure data-figure="stacking"></figure>

Bison's two wins are different matches, so both must count. With `UNION`, Bison loses the points of one win and drops from first place to third. We use `UNION ALL`.

### Step 4: score each row

A row now holds one team's goals beside the other side's. That is enough to give points: more goals is a win, equal goals is a draw. A `CASE` returns the value of the first test that is true.

<figure data-figure="scoring"></figure>

In the query, this `CASE` sits inside each half. We call the stacked list `sides` and its last column `pts`. A `WITH` clause gives the list that name, so the rest of the query can use it like a table.

### Step 5: add up each team

`GROUP BY team` makes one group for each team. `COUNT(*)` counts its matches, and `SUM` adds its points and goals.

<figure data-figure="totals"></figure>

The team list needs no extra work. A team has a group if it has a row in `sides`, and every team that played has one.

### Step 6: put the best team first

The first sort key is `points`, highest first. A second key matters only where the first one ties.

<figure data-figure="tie-break"></figure>

A tie can go deeper than that. These two small leagues need the third key and the fourth.

<figure data-figure="deeper-ties"></figure>

Each number needs its own `DESC`, because `DESC` applies only to the key it follows. The name has none, so it runs from A to Z. No two teams share a name, so no tie is left after it.

### The whole query

```sql
WITH sides AS (
  SELECT home_team AS team, home_goals AS scored, away_goals AS conceded,
         CASE WHEN home_goals > away_goals THEN 3
              WHEN home_goals = away_goals THEN 1
              ELSE 0 END AS pts
  FROM fixtures
  UNION ALL
  SELECT away_team, away_goals, home_goals,
         CASE WHEN away_goals > home_goals THEN 3
              WHEN away_goals = home_goals THEN 1
              ELSE 0 END
  FROM fixtures
)
SELECT team,
       COUNT(*) AS played,
       SUM(pts) AS points,
       SUM(scored) AS goals_for,
       SUM(conceded) AS goals_against,
       SUM(scored) - SUM(conceded) AS goal_difference
FROM sides
GROUP BY team
ORDER BY points DESC, goal_difference DESC, goals_for DESC, team ASC;
```

On our league it gives this table.

<figure data-figure="league"></figure>

### In the interview

Say first that each match is two results, one for each team. Then say your plan: one row for each team in each match, then a plain total. Ask how ties are broken before you write the sort.

Test it on small tables:

- a team that only plays away;
- a draw, where both sides get a point;
- one team with two matches that ended in the same score;
- two teams level on points, then level on goal difference too;
- an empty table, which must return nothing.

No column is ever NULL here. If matches still to be played were stored with NULL goals, neither test in the `CASE` would be true. The match would count as played, with 0 points for both sides. Leave such rows out with a `WHERE` in each half.

The query reads every match twice, then groups twice as many rows as there are matches. An index on the team columns does not save those reads, because the totals need every match. The last sort is small: it has one row for each team.

A mid-level answer gets every team, the draw and all four sort keys right. A senior answer also explains why `UNION` would lose matches. It says how to avoid adding up every match on each page view, such as a stored table updated when a match ends.

### Check yourself

1. In step 1, why does Stoat have no row when we group by `home_team`?
2. In step 2, what changes between the first read and the second?
3. In step 3, which row does `UNION` remove, and what does Bison lose?
4. In step 4, what do Otter and Stoat get for their draw if the `CASE` tests only for a win?
5. In step 5, which rows add up to Stoat's points?
6. In step 6, why is Stoat above Otter when both have the same points?
