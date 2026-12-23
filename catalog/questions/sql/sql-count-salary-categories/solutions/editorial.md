A credit union sorts its members into three income bands and counts each one. Below 30,000 is low, above 60,000 is high, and everything between, ends included, is average.

Take five members, 11 to 15. Two of them earn exactly 30,000 and 60,000, and member 13 has declared nothing.

<figure data-figure="goal"></figure>

The question is hard because of the high band. No member is in it, so no row of `members` mentions it, and it must still come back with 0.

## Fixed band list, then count members into it

### Step 1: give each member a band

A `CASE` turns an income into a band. It reads its tests in order and stops at the first one that is true. So the second test only sees incomes that are not below 30,000.

A comparison with NULL is neither true nor false. Step through what that does to member 13.

<figure data-figure="place"></figure>

We write all three tests and no `ELSE`. An undeclared income then gets no band, which is the rule we were given.

### Step 2: count each band

Now that each member has a band, the usual next move is `GROUP BY` on that band.

<figure data-figure="group-members"></figure>

The two counts are right and the third row is missing. No change to the count can fix this, because there is no high row to count in. The list of bands has to come from somewhere other than the members.

### Step 3: start from the bands

We know the three bands before we read any data, so we write them into the query. `VALUES` makes a small table from values we type, and `WITH` gives it the name `bands`. In the query we shorten `bands` to `b` and `members` to `m`.

A left join keeps every row of the table on its left, matched or not. We put `bands` there, and use the `CASE` from step 1 as the thing to match on.

<figure data-figure="band-list"></figure>

A plain join would keep only the matches, and high would be lost again.

### Step 4: count members, not rows

Each band now has at least one joined row. Group by the band and count, but take care what you count.

<figure data-figure="count"></figure>

`COUNT(*)` counts rows. `COUNT` of a column counts the rows where that column has a value. `member_id` is never NULL for a real member, so it is NULL only where a band matched nobody.

### The whole query

The band list gives the rows, the `CASE` in the `ON` clause places each member, and the count skips the empty match.

```sql
WITH bands(band) AS (VALUES ('low'), ('average'), ('high'))
SELECT b.band AS band,
       COUNT(m.member_id) AS member_count
FROM bands b
LEFT JOIN members m
  ON CASE
       WHEN m.household_income < 30000 THEN 'low'
       WHEN m.household_income <= 60000 THEN 'average'
       WHEN m.household_income > 60000 THEN 'high'
     END = b.band
GROUP BY b.band;
```

With no members at all, the left join still gives three rows, each with NULL for the member. So an empty table returns three zeros.

### In the interview

Say first that the result always has three rows, so the rows can't come from the members. Then say where an undeclared income goes, before you write the `CASE`.

Test by hand: a table with nobody high, incomes of exactly 30,000 and 60,000, a member with a NULL income, and an empty table. Check that an empty band shows 0, not 1.

The band list has three rows, so the query compares each member with three bands at most. The work grows with the number of members. An index on `household_income` can't help this join, because the match is on the result of a `CASE`. On a very large table, group the members by band first, then left join those few counts to the band list and turn a missing count into 0. That reads the table once.

At mid level, keep the empty band and get both ends right. At senior level, also explain why `COUNT(*)` gives 1 there, and say what the query reads on a large table.

### Check yourself

1. In step 1, which band does `ELSE 'high'` give member 13, and why?
2. In step 2, why does `GROUP BY` give no high row?
3. In step 3, which table must be on the left of the join, and what would a plain join lose?
4. In step 4, what does `COUNT(*)` count for high, and why is `COUNT(m.member_id)` different?

## One count per band, stacked

With only three bands, we can also write three small queries and stack their results.

<figure data-figure="three-counts"></figure>

`COUNT(*)` is safe here. No join adds an empty row, so a band with nobody in it has no rows left to count.

```sql
SELECT 'low' AS band, COUNT(*) AS member_count
FROM members
WHERE household_income < 30000
UNION ALL
SELECT 'average', COUNT(*)
FROM members
WHERE household_income BETWEEN 30000 AND 60000
UNION ALL
SELECT 'high', COUNT(*)
FROM members
WHERE household_income > 60000;
```

Each filter stands alone here, so each must get its own ends right. The average filter is the one that goes wrong.

<figure data-figure="ends"></figure>

This version is shorter to explain, and each filter can use an index on `household_income`. Without an index it reads the whole table three times. Every new band adds another query, so the band list is easier to extend.
