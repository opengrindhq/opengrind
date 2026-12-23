A cafe has a catalogue, the list of items it sells now. We want the patrons who have bought every item in it. Here are four patrons and their purchases.

<figure data-figure="meet"></figure>

By hand we check the items one by one. A query needs one test that works for a catalogue of any size. The hard part is finding a count that means "has everything".

## Join to the catalogue, then count distinct items

### Step 1: count each patron's purchases

If the catalogue has two items, a patron who has everything should have two purchases. So group the purchases by patron and compare each count with the catalogue's size.

<figure data-figure="count-rows"></figure>

All three verdicts are wrong. The test counts purchases, and we want items. A repeat purchase adds a row but no new item.

### Step 2: count each item once

`COUNT(DISTINCT u.item_code)` ignores repeats. It counts how many different codes a patron has.

<figure data-figure="count-kinds"></figure>

Omar is fixed. What's left is `X9`, an item the cafe no longer sells. It can stand in for a missing item, as it does for Pia. It can also push a complete patron past the total, as it does for Nia.

### Step 3: keep only catalogue items

Changing the `=` to `>=` would bring Nia back, but Pia would stay too. The fix is to drop the outside items before counting.

<figure data-figure="catalogue-join"></figure>

`item_code` is the primary key of `cafe_items`, so a purchase matches at most one row there. The join can remove purchases, but it never multiplies them.

### Step 4: compare with the whole catalogue

Now count the different items again, on the rows that are left.

<figure data-figure="count-items"></figure>

The size comes from its own small query, `(SELECT COUNT(*) FROM cafe_items)`. A typed number would be wrong as soon as the cafe adds an item.

The test goes in `HAVING`, not `WHERE`. `WHERE` looks at single rows before they are grouped, and the count exists only after.

### Step 5: group by the patron, not the name

The result shows only `patron_name`, so it is tempting to group by that alone. Two patrons can share a name.

<figure data-figure="same-name"></figure>

So `patron_id` goes in the `GROUP BY`, as in every step so far. We add `patron_name` because we select it, and many databases ask for that.

### The whole query

```sql
SELECT p.patron_name
FROM patrons p
JOIN cafe_purchases u ON u.patron_id = p.patron_id
JOIN cafe_items i ON i.item_code = u.item_code
GROUP BY p.patron_id, p.patron_name
HAVING COUNT(DISTINCT i.item_code) = (SELECT COUNT(*) FROM cafe_items);
```

An empty catalogue needs no extra line. The join to it matches nothing, so there are no groups and no rows come back.

### In the interview

Say first what makes a patron qualify: every catalogue item, at least once. Then name the two things that can fool a count, repeats and items outside the catalogue, before you write any SQL.

Test small tables by hand:

- a patron who bought one item several times;
- a patron with an outside item in place of a missing one;
- a patron with no purchases, and an empty catalogue;
- two patrons with the same name.

The query reads every purchase once, so the work grows with that table. The catalogue is small, and its primary key makes each match quick. An index on `cafe_purchases(patron_id, item_code)` holds both columns the query needs, already in patron order. The database can then read the index alone, and may skip a sort.

Some interviewers ask for a second way: keep a patron when no catalogue item is missing from their purchases. It needs no counting, but with an empty catalogue nothing is missing for anyone, so everyone comes back. This task would need an extra test for that.

At mid level, reach the distinct count over catalogue items and explain both traps. At senior level, also say why an equal count proves the set is complete, and what an index can and can't save.

### Check yourself

1. In step 1, how does Omar reach the right count without having every item?
2. In step 2, why does `X9` let Pia in and push Nia out?
3. In step 3, why can the join to `cafe_items` never add rows?
4. In step 4, why can a patron's count never be higher than the catalogue's size?
5. In step 5, what happens to the two patrons called Kit when you group by name?
