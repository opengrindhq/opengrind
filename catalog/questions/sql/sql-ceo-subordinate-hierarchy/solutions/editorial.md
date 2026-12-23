A ferry line keeps its crew in one table. Each row names the member's superior in `reports_to`. The top member has none.

Here are the rows we follow through the whole story.

<figure data-figure="crew"></figure>

We want each member's depth, and the pay of everyone from the top down to them. The hard part is that nobody says how many levels there are.

## Walk down from the top, carrying the total

### Add up one chain by hand

Take Lu, the deepest member, and follow the path from Ines down to Lu.

<figure data-figure="one-chain"></figure>

We never add the whole path again. A member's total is their superior's total plus their own pay. Their depth is their superior's depth plus one. So once we know a superior's two numbers, we know the next member's.

### Find the top

The chain needs a first row, and that is the top member. The table marks it with a NULL in `reports_to`.

<figure data-figure="start"></figure>

An id says who a member is, not where they stand. So we test `reports_to IS NULL`. A test with `= NULL` would find nobody, because a comparison with NULL is never true.

### One join a level

To go down a level, we can join the table to itself. One join gives the members right under Ines, and we add the two pays. A second join gives the level below, with one more pay to add.

<figure data-figure="fixed-joins"></figure>

A third join would reach Lu, and then fail on a longer chain. We need one step that repeats for as long as it finds someone.

### Repeat the step until nobody is left

A recursive common table expression (CTE) does this. It is a named query that reads its own rows. Its first part, the base case, runs once and gives the top. Its second part runs again and again, each time on the rows the last round found.

```sql
WITH RECURSIVE chain(member_id, depth_level, chain_pay_total) AS (
  SELECT member_id, 0, pay_per_shift
  FROM crew_members
  WHERE reports_to IS NULL
  UNION ALL
  SELECT c.member_id,
         ch.depth_level + 1,
         ch.chain_pay_total + c.pay_per_shift
  FROM crew_members c
  JOIN chain ch ON c.reports_to = ch.member_id
)
```

Follow the two numbers each row carries. "From above" is the superior's total.

<figure data-figure="rounds"></figure>

Each round is one level, so a round finds only members at its own depth. Every member has one superior, so the walk finds each member once. That is why `UNION ALL` is safe here.

### Keep the members who manage nobody

Some queries start one level down, from the members who manage someone. It looks like a harmless shortcut.

<figure data-figure="leaves"></figure>

Managing someone decides whether the walk goes on below a member. It must not decide whether that member is in the answer.

### Put the names back and drop the top

The walk carries ids, because two members can share a name. The last step joins the ids to `crew_members` for the names and leaves out depth 0.

<figure data-figure="outcome"></figure>

Ines had to be in the walk, since every total starts with that pay. The answer is only for members below the top, so Ines leaves at the end.

The two members named Bea give equal rows. Adding `DISTINCT` to be safe would merge them and lose a member. The rows can come in any order, so the query needs no `ORDER BY`.

### The whole query

```sql
WITH RECURSIVE chain(member_id, depth_level, chain_pay_total) AS (
  SELECT member_id, 0, pay_per_shift
  FROM crew_members
  WHERE reports_to IS NULL
  UNION ALL
  SELECT c.member_id,
         ch.depth_level + 1,
         ch.chain_pay_total + c.pay_per_shift
  FROM crew_members c
  JOIN chain ch ON c.reports_to = ch.member_id
)
SELECT m.member_name,
       ch.depth_level,
       ch.chain_pay_total
FROM chain ch
JOIN crew_members m ON m.member_id = ch.member_id
WHERE ch.depth_level > 0;
```

An empty table gives no base row, so the result is empty. A table with only the top gives one row at depth 0, which the last line drops.

### In the interview

Say first that the table is a tree of unknown depth, so one step must repeat. Then say what each row carries down: a depth and a total.

Test a chain of three levels or more, a direct report who manages nobody, and a top whose id is not the smallest. Then test two members with the same name and pay, a table with only the top, and an empty table.

Each round looks for the reports of the members just found. With no index on `reports_to`, every round scans the whole table. An index on `reports_to` turns each look into a quick lookup, so the work grows with the number of members.

A mid-level candidate gets the repeated step right and carries the total. A senior candidate also says why the walk ends, what the index changes, and what a loop in the data would do. Here the statement rules a loop out: every chain leads to the top.

### Check yourself

1. You know the chain total of Lu's superior. What else do you need for Lu's total?
2. Why is `reports_to IS NULL` a safer start than the smallest id?
3. How many joins reach Lu? How many would a chart one level deeper need?
4. Which rows does round two read, and what makes the walk stop?
5. Why do both members named Bea belong in the answer, though nobody reports to them?
6. Why does the top stay in the walk until the last step?
7. What would `DISTINCT` do to the two rows for Bea?
