A film studio wants the average years of experience on each shoot. The titles, the people and the link between them sit in three tables.

<figure data-figure="studio"></figure>

The hard part is deciding whose years go into each average: a shoot can have nobody, a person can be on two shoots, and two people can have the same years.

## Join the three tables and average each shoot

### Join titles and years through staffing

No table holds both a title and years, so we need all three. A join pairs rows of two tables where a condition holds. Here the condition is an equal id. We join `staffing` to `crew` on `crew_id`, and to `shoots` on `shoot_id`.

<figure data-figure="matched"></figure>

Caro works on two shoots, and that is not a duplicate to remove. The question counts Caro in both averages.

### Leave out the shoot with no crew

Glass House is not in the joined rows. It is tempting to bring it back with a `LEFT JOIN`, which keeps every row of the first table even when nothing matches.

<figure data-figure="no-crew"></figure>

So the plain `JOIN`, also called an inner join, already does what the question asks. It needs no extra filter.

### Make one group for each shoot

We still have one row for each person, and we want one for each shoot. `GROUP BY` collects the rows that share a value and turns each group into one output row. We group by `shoot_id`, because the id is what tells one shoot from another. We add `shoot_title` because we want to show it.

<figure data-figure="piles"></figure>

### Count every person

It can feel safer to write `DISTINCT`, which drops repeated values. Inside `AVG` it drops repeated years, not repeated people.

<figure data-figure="same-years"></figure>

No person is repeated within a shoot, because `staffing` has one row for each person on a shoot. So there is nothing to drop.

### Keep the fraction, then round

The last step is the division. `AVG` does it for us. Writing it by hand as a sum over a count goes wrong in SQLite.

<figure data-figure="fraction"></figure>

If you do divide by hand, write `1.0 * SUM(...) / COUNT(*)`. One decimal number in the division is enough to keep the fraction. Round once, at the end.

Here is the whole query.

```sql
SELECT s.shoot_title AS shoot_title,
       ROUND(AVG(c.years_experience), 2) AS avg_years_experience
FROM shoots s
JOIN staffing st ON st.shoot_id = s.shoot_id
JOIN crew c ON c.crew_id = st.crew_id
GROUP BY s.shoot_id, s.shoot_title;
```

### In the interview

Say first what one joined row means: one person on one shoot. Then say that a shoot with no crew has no such row, so a plain join leaves it out. After that the query is short.

Test it on small tables:

- a shoot with no crew, which must not appear
- a person on two shoots
- two people with the same years on one shoot
- a shoot with one person, whose average is that person's years
- an average that does not come out even
- an empty `staffing` table, which gives no rows

`years_experience` is never `NULL` here. If it could be, `AVG` would skip those people in both the total and the count. Ask whether that is what the studio wants.

The query reads each staffing row once and looks up its crew row and its shoot by primary key, the column that identifies a row. Then it groups the rows. Every shoot is in the result, so an extra index saves little. For a single shoot, the primary key on `(shoot_id, crew_id)` finds its crew directly.

A mid-level answer picks the plain join and keeps the fraction. A senior answer also says why `DISTINCT` is wrong here, and why the group uses `shoot_id` and not the title alone. Titles are unique today, but the id stays right if two shoots ever share one.

### Check yourself

- Why does Caro appear twice in the joined rows, and why is that right?
- What does a `LEFT JOIN` from `shoots` return for Glass House?
- What does one row mean before `GROUP BY`, and what does it mean after?
- Which person does `AVG(DISTINCT years_experience)` leave out of Night Ferry?
- Why does `SUM(...) / COUNT(*)` give a whole number in SQLite?

## Average per shoot in a subquery, then join

The titles play no part in the averages. So we can work out the averages first, by `shoot_id` alone, in a subquery: a query in brackets whose rows we use like a table. Then we join the titles to its rows.

<figure data-figure="averages-first"></figure>

```sql
SELECT s.shoot_title AS shoot_title,
       ROUND(x.avg_years, 2) AS avg_years_experience
FROM shoots s
JOIN (
  SELECT st.shoot_id AS shoot_id,
         AVG(c.years_experience) AS avg_years
  FROM staffing st
  JOIN crew c ON c.crew_id = st.crew_id
  GROUP BY st.shoot_id
) x ON x.shoot_id = s.shoot_id;
```

It gives the same rows, with more to write. It helps when you want many columns of `shoots`, since none of them has to go into `GROUP BY`. It also helps when you join a second table with many rows for each shoot, such as shooting days. Joined in one query, those rows would repeat each person's years, and a total or a head count would come out too high. For this question, prefer the single join.
