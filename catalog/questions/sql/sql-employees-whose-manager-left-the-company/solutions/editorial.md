A bakery wants a list of low-paid bakers whose lead has left. A lead who leaves loses their row, but the bakers they led still hold the old id.

Here is the bakery we follow to the end, with the answer worked out by hand.

<figure data-figure="by-hand"></figure>

The hard part is looking for a row that isn't there. A lead who left can't be found, and neither can a lead who never existed.

## Check the lead row for each low-paid baker

### Drop the bakers paid too much

The pay test needs only the baker's own row, so we start there. The limit is strict: the pay must be under 30000, not equal to it. The second table below is another bakery, where one baker earns exactly the limit.

<figure data-figure="pay-line"></figure>

Three of our bakers pass. Their pay says nothing about their leads, so we have to look those up.

### Look for the lead in the same table

Leads are bakers too, so their rows are in `bakers`. The query reads that table twice, under two short names. `b` is the baker we are checking, and `m` is a row that might be their lead.

For one baker, this search looks for the lead's row:

```sql
SELECT 1 FROM bakers AS m WHERE m.baker_id = b.lead_baker_id
```

A query inside another query is called a subquery. The `1` is a filler: we only care whether a row comes back. `NOT EXISTS (...)` around it is true when no row does.

<figure data-figure="find-lead"></figure>

The search can't tell Jun and Kit apart. Both find nothing, for different reasons.

### Ask whether there was a lead at all

Jun's `lead_baker_id` is an id with no row. Kit's is NULL, which means there never was a lead. The next picture puts all four bakers through the tests, then adds the one that is missing.

<figure data-figure="all-tests"></figure>

Each test removes a baker that the other two let through. Leave one out, and the answer has a row too many.

### A left join needs the same test

Many people write the search as a `LEFT JOIN`. It keeps every row of the first table, and fills in NULL where the second has no match. Then `m.baker_id IS NULL` marks a baker whose lead was not found.

<figure data-figure="left-rows"></figure>

The join works once `b.lead_baker_id IS NOT NULL` is in `WHERE`. It is a fair second way to write this query. `NOT EXISTS` says more plainly what we mean.

### Search every row for the lead

It is tempting to cut the table down to the low-paid bakers first, and use that short table for everything. Watch what happens to Gil, whose lead is well paid.

<figure data-figure="short-search"></figure>

So the pay test goes on `b` only. The search for `m` has no pay limit.

### The whole query

```sql
SELECT b.baker_id, b.baker_name
FROM bakers AS b
WHERE b.annual_pay < 30000
  AND b.lead_baker_id IS NOT NULL
  AND NOT EXISTS (
    SELECT 1 FROM bakers AS m
    WHERE m.baker_id = b.lead_baker_id
  )
ORDER BY b.baker_id;
```

`ORDER BY` is part of the task. Without it, a database may return the rows in any order.

### In the interview

Say first what a NULL lead means here: no lead at all, so nobody has left. Then name the three tests before you write them.

Test it on small tables:

- a baker with no lead, who must stay out;
- a baker paid exactly 30000, who must stay out;
- a low-paid baker whose lead is here and well paid, who must stay out;
- a single baker whose lead is gone, who must come back;
- an empty table, which returns no rows.

The query reads each baker once. For each one who passes the first two tests, it looks up a single `baker_id`. That column is the primary key, so it already has an index, and each lookup goes straight to the row. An index on `annual_pay` can save reading the whole table when few bakers are under the limit.

A mid-level answer writes the three tests and explains why Kit needs the third. A senior answer also says why the lead must be searched for in the whole table. It then suggests a foreign key, a rule in the database that stops `lead_baker_id` from holding an id with no row. When a lead leaves, that rule can set the id to NULL, but then nobody can tell who lost a lead.

### Check yourself

- Why does a baker paid exactly 30000 stay out?
- Jun and Kit both find no lead. What is different about them?
- Which test drops Gil, and which drops Hana?
- After the left join, what are the two reasons that `m.baker_id` can be NULL?
- Why would a pay limit on `m` bring Gil back?

## Compare the lead against the list of ids

The same question can be asked with a list. Collect every `baker_id`, then keep each low-paid baker whose lead is not in it. The first two tables below do that. The last two show what happens when the list is built from the wrong column.

<figure data-figure="two-lists"></figure>

```sql
SELECT baker_id, baker_name
FROM bakers
WHERE annual_pay < 30000
  AND lead_baker_id NOT IN (SELECT baker_id FROM bakers)
ORDER BY baker_id;
```

`NOT IN` is true only when the value differs from every item in the list. A NULL on either side makes a comparison NULL, which is not true. That helps with Kit's lead, and it hurts when the NULL is inside the list. The wrong list also asks the wrong question: whether this baker leads anyone.

This query is shorter, and it is right because `baker_id` is a primary key and never NULL. It drops Kit without saying so, and a reader may miss that. Prefer `NOT EXISTS` when the list's column could hold a NULL, or when you want the rule about NULL written out.
