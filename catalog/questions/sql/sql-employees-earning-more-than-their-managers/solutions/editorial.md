A ferry line keeps its whole crew in one table. We want the name of everyone who is paid more than the person who leads them.

Here is the crew we follow to the end, with the answer worked out by hand.

<figure data-figure="crew-table"></figure>

The hard part is that the two pays we compare are on different rows of the same table.

## Match each crew member to their lead

### Read the table twice

`WHERE` looks at one row at a time, and Lena's row doesn't hold Tomas's pay. So we join the table to itself, which is called a self-join. Each copy gets a short name, an alias: `c` for the crew member and `l` for the lead.

A `lead_id` holds the `crew_id` of the lead, so the match is `l.crew_id = c.lead_id`.

<figure data-figure="find-lead"></figure>

Ines and Omar drop out here, which is what the question asks for. We don't need a test for either of them.

### Keep the higher pay

Each joined row now holds one person and that person's lead. One comparison in `WHERE` finishes the job.

<figure data-figure="compare-pay"></figure>

The test is `>`, not `>=`. Deepak earns the same as Tomas, and equal pay is not higher.

Lena is compared with Tomas only. It doesn't matter that Ines, at the top, earns more than Lena.

### Which side is the lead?

The two copies hold the same columns, so nothing stops you from joining them the wrong way round. The query still runs, and it answers another question.

<figure data-figure="wrong-way"></figure>

To check your own join, read it aloud: "the lead's `crew_id` is the crew member's `lead_id`."

### Why a missing lead must not become zero

Some people reach for a `LEFT JOIN`, which keeps a crew member even when no lead matches. That does no harm by itself. The trouble starts when the missing pay is filled in.

<figure data-figure="fill-zero"></figure>

Adding `OR l.crew_id IS NULL` to the test makes the same mistake, because it lets in everyone who has no lead row.

### The whole query

```sql
SELECT c.full_name
FROM ferry_crew AS c
JOIN ferry_crew AS l ON l.crew_id = c.lead_id
WHERE c.pay > l.pay;
```

### In the interview

Say first that both pays are in one table, so you will read it twice: once for the crew member, once for the lead. Name the two copies before you write the join.

Test it on small tables:

- one person with no lead, which returns nothing;
- a `lead_id` that matches no row, which is left out;
- a crew member and a lead on equal pay, who must stay out;
- two crew members with the same name who both qualify, which returns the name twice. `DISTINCT` would lose one of them.

The query reads each crew member once and looks up one lead by `crew_id`. That column is the primary key, so it is already indexed and each lookup is short. The work grows in step with the number of rows. An index on `lead_id` would help only if the database started from the leads and looked for the people they lead.

A mid-level answer writes the self-join and explains why Ines is not returned. A senior answer also says that a crew member has at most one lead row, because `crew_id` is unique, so the join can't return the same person twice. It may suggest a foreign key too, a rule in the database that stops a `lead_id` from pointing at nobody.

### Check yourself

- Why can't a `WHERE` on a single copy of the table find Lena?
- Which two crew members get no arrow, and what makes them different?
- Why is Deepak left out, and which test would let Deepak in?
- If the query returns Ines, what is wrong with the join?
- What does filling a missing pay with zero claim about Omar's lead?

## Look up the lead's pay for each crew member

A subquery is a query inside another query. Here it fetches one value for each crew member: the pay of the row their `lead_id` names. It is a correlated subquery, because it uses a value from the outer row, `c.lead_id`.

<figure data-figure="look-up"></figure>

```sql
SELECT c.full_name
FROM ferry_crew AS c
WHERE c.pay > (SELECT l.pay FROM ferry_crew AS l WHERE l.crew_id = c.lead_id);
```

This is safe only because `crew_id` is unique, so the subquery finds one row at most. The cost is about the same as the join's: one short lookup by primary key for each crew member.

It reads well when you need a single value from the lead. Prefer the join when you also want to show the lead's name or pay, since both are already on the joined row.
