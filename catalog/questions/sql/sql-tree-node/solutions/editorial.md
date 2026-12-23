A choir keeps its sections in one table, and a section can sit inside another. We want a label for each: Root at the top, Leaf at the bottom, Inner in between.

These five sections are the example for the whole story.

<figure data-figure="shape"></figure>

A section's own row says what is above it. What makes the question hard is the other half: no row says what is inside its section.

## Count the children, then label each section

### Step 1: find the two facts

Each label comes from two yes-or-no facts. Is anything above this section? Is anything inside it?

The first fact is in the section's own `sits_under`. For the second, look for the section's id in the `sits_under` of other rows.

<figure data-figure="two-facts"></figure>

So the query must read the table twice, once for the sections and once for their children.

### Step 2: join the children, and see what repeats

A section's children are the rows whose `sits_under` is its id. The first idea is a left join from each section to those rows. A left join keeps every section, even one with no match.

<figure data-figure="repeats"></figure>

A join gives a row for each match, so a parent comes back once for each child. We don't need the children themselves. We only need to know how many there are.

### Step 3: count the children first

So we shrink the children to one row for each parent before joining. Group the rows by `sits_under` and count each group.

<figure data-figure="count-kids"></figure>

```sql
SELECT sits_under AS parent_id, COUNT(*) AS kids
FROM sections
WHERE sits_under IS NOT NULL
GROUP BY sits_under
```

The result lists only sections that hold something. The others still need a row in the answer.

### Step 4: attach the counts

Now join the sections to the counts. The counts have one row for each parent, so this join can't repeat a section.

<figure data-figure="attach"></figure>

It must be a left join, so that a section with no count stays. Its `kids` is NULL, which here means nothing is inside.

### Step 5: label from the top

Both facts are now in one row. A `CASE` reads them: it runs its tests in order and stops at the first one that is true.

<figure data-figure="label"></figure>

For a leaf, `kids > 0` compares NULL with zero. That gives NULL, which is not true, so the row goes on to `ELSE`.

### Why the Root test comes first

The two facts can both be "no". Stage Crew has nothing above it and nothing inside it, and the statement calls that a Root.

<figure data-figure="test-order"></figure>

### A shortcut that a NULL breaks

Many people skip the count and look for each id in the list of parents. An id that is not in the list belongs to a leaf.

<figure data-figure="null-list"></figure>

Unless the table is empty, some section is a Root, so the list always holds a NULL. If you use `NOT IN`, take the NULLs out of the list first.

### The whole query

```sql
SELECT s.section_id,
       s.section_name,
       CASE
         WHEN s.sits_under IS NULL THEN 'Root'
         WHEN k.kids > 0 THEN 'Inner'
         ELSE 'Leaf'
       END AS node_type
FROM sections s
LEFT JOIN (
  SELECT sits_under AS parent_id, COUNT(*) AS kids
  FROM sections
  WHERE sits_under IS NOT NULL
  GROUP BY sits_under
) k ON k.parent_id = s.section_id
ORDER BY s.section_id;
```

On the example it gives each section once, with its kind.

<figure data-figure="answer"></figure>

### In the interview

Say the two facts first, and where each is written. Then ask about the section with nothing above and nothing inside, because it decides which test comes first.

Test four small tables by hand: a lone section, a parent with three children, a chain of three, and an empty table. The parent with three children shows a repeated row, and the lone section shows a wrong test order.

`EXISTS` also works in place of the count. It asks whether any row has this id in `sits_under`, so it never repeats a section, and a NULL doesn't upset it. The count is handy when the next question is how many children each section has.

The query reads the table twice: once to count, once to label. Every section is returned, so a full read can't be avoided. An index on `sits_under` lets the database count the groups in order, with no sort. With `EXISTS` it matters more: each section looks up its children in the index and doesn't scan the table.

At mid level, return one row for each section and test for Root first. At senior level, also explain why `NOT IN` fails here, and what the index changes.

### Check yourself

1. In step 1, which fact is in the section's own row, and where is the other?
2. In step 2, how many rows would a parent with three children fill?
3. In step 3, why do the rows with NULL in `sits_under` go?
4. In step 4, which sections would an inner join lose?
5. In step 5, what is `kids` for a leaf, and which part of the `CASE` catches it?
6. Which section gets the wrong label if Leaf is tested first?
7. Why does `NOT IN` never give true on this table?
