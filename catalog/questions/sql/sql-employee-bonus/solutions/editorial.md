A choir pays its members a stipend for the season. We want the members who get under 1000 pounds, and the members who were given no stipend at all.

Here are the two tables we follow to the end, with the answer worked out by hand.

<figure data-figure="two-tables"></figure>

The hard part is that two members have no amount, for different reasons. Davi's amount is not set yet, and Elsa has no stipend row. Only Elsa belongs in the answer.

## Keep every member, then filter the stipend side

### A plain join loses Elsa

The names are in one table and the amounts in the other, so we need a join on `member_id`. A plain `JOIN` keeps only the pairs that match.

<figure data-figure="plain-join"></figure>

We need a join that keeps a member even when nothing matches.

### Keep every member

A `LEFT JOIN` keeps every row of the table written before it, here `choir_members`. Where no stipend matches, it fills the stipend columns with NULL.

The picture shows the members, with the columns the join adds beside them.

<figure data-figure="every-member"></figure>

Davi and Elsa now show the same NULL amount. Keep an eye on `s.member_id`, the one column where they differ.

### Test the amount

Now `WHERE` can test the amount: `s.amount_gbp < 1000`. Below is that test for each member, then the rows it keeps. Beside them are the rows we would get with `<=`.

<figure data-figure="amount-test"></figure>

The left join kept Elsa, and this filter threw Elsa away again. It gives the same rows as the plain join would.

### Ask for the missing row, not the missing amount

Elsa needs a separate test. `IS NULL` is the way to ask whether a value is NULL, and it always gives true or false. The question is which column to ask about. The picture tries both, then shows the rows we get if we pick the amount.

<figure data-figure="which-null"></figure>

`s.member_id` is the primary key of `stipends`, so a real stipend row always has one. A NULL there can only mean that no row matched.

### Put the two tests together

A member comes back for either reason, so the tests are joined with `OR`. For Davi, one test is false and the other is NULL. The unknown amount might be under 1000, so `OR` gives NULL, and `WHERE` doesn't keep the row.

<figure data-figure="whole-test"></figure>

### The whole query

```sql
SELECT m.full_name, s.amount_gbp
FROM choir_members m
LEFT JOIN stipends s ON s.member_id = m.member_id
WHERE s.member_id IS NULL OR s.amount_gbp < 1000;
```

### In the interview

Say first that a missing row and an amount that is not set are two different cases. Ask what should happen to each. Then write the join, and the two tests.

Test it on small tables:

- a member with no stipend row, who comes back with NULL;
- a stipend row whose amount is NULL, which stays out;
- a stipend of exactly 1000, which stays out;
- no members at all, which returns nothing, even if `stipends` has rows.

The query reads each member once and looks up one stipend by `member_id`. That is the primary key of `stipends`, so each lookup is short. The work grows with the number of members. An index on `amount_gbp` wouldn't help here, because the members with no row can't be found in it.

A mid-level answer uses the left join and explains why the amount test alone loses Elsa. A senior answer also explains why it tests `s.member_id` and not the amount, before anyone asks about Davi.

### Check yourself

- Why can't a `WHERE` after the plain join bring Elsa back?
- After the left join, what does `s.member_id` hold for Davi, and what for Elsa?
- What does `NULL < 1000` give, and what does `WHERE` do with it?
- Which member comes back by mistake if the second test is `s.amount_gbp IS NULL`?
- What do the two tests give for Davi, and why is that not enough to be kept?

## Two groups added together

This is another way to get the same rows. The answer holds two kinds of member, so we can write one query for each and stack the results. The second query uses `NOT EXISTS`, which is true when the query inside it finds no row.

<figure data-figure="two-groups"></figure>

```sql
SELECT m.full_name, s.amount_gbp
FROM choir_members m
JOIN stipends s ON s.member_id = m.member_id
WHERE s.amount_gbp < 1000
UNION ALL
SELECT m.full_name, NULL
FROM choir_members m
WHERE NOT EXISTS (SELECT 1 FROM stipends s WHERE s.member_id = m.member_id);
```

No member can be in both groups, so nobody is listed twice. That makes `UNION ALL` safe. Plain `UNION` is not, because two members can share a name.

<figure data-figure="same-names"></figure>

This form says each rule on its own, which helps when the two groups need different columns or labels. It goes through the members twice, though. The left join does the same work in one pass, so prefer it here.
