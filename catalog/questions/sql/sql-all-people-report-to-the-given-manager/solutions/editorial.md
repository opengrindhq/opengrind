A clinic keeps its staff in one table. Each row names the member's manager in `reports_to`. Maya, staff 1, is the head, and Maya's own row points back at Maya.

Here are the eight rows we follow through the whole story.

<figure data-figure="staff"></figure>

We want everyone who answers to Maya, directly or through other managers. Two things make it hard. Nobody tells us how many levels the clinic has. And Maya's row points back at itself.

## Walk down from the head

### Start with who reports to Maya

The first level is the easy one. Which rows have `reports_to = 1`?

<figure data-figure="direct"></figure>

Three rows match. Tomas and Ruth are real reports. Maya matches too, because Maya's row reports to staff 1. Maya is the head, not someone under the head, so we add `staff_id <> 1`. That leaves Tomas and Ruth, and they are where the walk starts.

### One join a level

To reach the next level, join the table to itself. Match each member found with the rows whose `reports_to` is that member's id. That finds Ivo under Tomas, and Nadia under Ruth.

<figure data-figure="fixed-joins"></figure>

One join reaches two levels, and Ken is missing. Ken reports to Ivo, so Ken sits three levels down. Each extra level needs another join, and no one can say how deep a clinic goes. Ten joins still miss an eleventh level.

### Repeat until nothing is new

We want one step, repeated. A recursive common table expression (CTE) does that: a query that feeds its own rows back in. Its base case runs once and gives the first round. Its recursive step runs on the last round's rows and gives the next. The walk stops when a round finds nobody.

```sql
WITH RECURSIVE under_head(staff_id, depth) AS (
  SELECT staff_id, 1 FROM clinic_staff
  WHERE reports_to = 1 AND staff_id <> 1
  UNION
  SELECT s.staff_id, u.depth + 1
  FROM clinic_staff s
  JOIN under_head u ON s.reports_to = u.staff_id
)
```

The `depth` column counts the rounds, so we can see them. Round n finds level n.

<figure data-figure="rounds"></figure>

Round one is the base case, Tomas and Ruth. Round two looks for rows whose `reports_to` is 2 or 6, and finds Ivo and Nadia. Round three looks for 3 or 4 and finds Ken. Round four looks for 5, finds nobody, and the walk stops.

### Keep the head out of the base case

Why does the base case say `staff_id <> 1`? Suppose it keeps Maya. Round two then finds everyone who reports to a round-one member. Maya's row reports to staff 1, so Maya comes back, and Tomas and Ruth come back again with Maya.

<figure data-figure="going-round"></figure>

Every round repeats them. With `UNION ALL` the walk never ends. With `UNION` and no depth column it ends, but staff 1 is in the answer. Both are wrong, so the walk starts below the head.

### Put the names back, in order

The walk finds ids, in round order: 2, 6, 3, 4, 5. The last step joins them to `clinic_staff` for the names and sorts by `staff_id`, as the statement asks.

<figure data-figure="outcome"></figure>

### A chain that never reaches the head

Another tempting query returns everyone with a manager on record, except those who manage themself. It passes simple examples.

<figure data-figure="stranger"></figure>

It returns Pia. Pia's manager is Omar, and Omar has no manager on record. Pia's chain ends at NULL and never reaches Maya. Having a manager is not the same as being under the head. The walk down never visits Omar or Pia, because nobody it found reports to Omar.

### The whole query

```sql
WITH RECURSIVE under_head(staff_id) AS (
  SELECT staff_id
  FROM clinic_staff
  WHERE reports_to = 1 AND staff_id <> 1
  UNION
  SELECT s.staff_id
  FROM clinic_staff s
  JOIN under_head u ON s.reports_to = u.staff_id
)
SELECT s.staff_id AS id, s.full_name AS name
FROM clinic_staff s
JOIN under_head u ON u.staff_id = s.staff_id
ORDER BY s.staff_id;
```

The answer needs no depth, so the final query drops that column. `UNION` also removes a member found twice.

### In the interview

Say first that the table is a tree, and that the number of levels is unknown, so one step must repeat. Then say why the walk starts below the head.

Test a chain of three levels or more, a head with nobody under it, a member with no manager on record, and a manager id that is not a row. Each of these is the kind of case that breaks a fixed number of joins, or a walk that starts at the head.

Each member found needs a look for the people who report to them. Without an index on `reports_to`, each look scans the table. With one, each look is a lookup, and the work grows with the size of the head's tree.

A mid-level candidate gets the repeated step working and leaves the head out. A senior candidate also explains why the walk ends, and what the index changes.

### Check yourself

1. Which rows does `reports_to = 1` match, and which of them is not under the head?
2. How many joins would reach Ken? How many for a clinic one level deeper?
3. Which part of the CTE runs once, and when does the walk stop?
4. What does round two find if the base case keeps Maya?
5. Why is a manager on record not enough? Where does Pia's chain end?

## Walk up from each member

This approach starts from a member and climbs. Ask for the member's manager, then that manager's manager, until the climb reaches staff 1 or runs out of managers.

<figure data-figure="climb"></figure>

Ken climbs through Ivo and Tomas and arrives at Maya, so Ken is kept. Pia climbs to Omar, then to NULL, so Pia is dropped.

```sql
WITH RECURSIVE chain(start_id, cur_id) AS (
  SELECT staff_id, reports_to
  FROM clinic_staff
  WHERE staff_id <> 1
  UNION
  SELECT chain.start_id, s.reports_to
  FROM chain
  JOIN clinic_staff s ON s.staff_id = chain.cur_id
  WHERE chain.cur_id <> 1
)
SELECT s.staff_id AS id, s.full_name AS name
FROM chain
JOIN clinic_staff s ON s.staff_id = chain.start_id
WHERE chain.cur_id = 1
ORDER BY s.staff_id;
```

The `WHERE chain.cur_id <> 1` stops each climb at the head, so Maya's self-reference never loops. Every member climbs, even those far from the head, so this does more work than walking down. It wins when you are asked about one member: climb from that member alone, and stop at the first answer.
