A film company puts its crew in units. Some crew members work in one unit and some in several, and each has one home unit. Here are four of them.

<figure data-figure="meet"></figure>

Two different rules decide the home: the flag for some members, the number of postings for others. The hard part is applying both and still getting one row for each member.

## Flagged row, or the only posting

### Try the flag alone

The home unit is flagged 'Y', so the obvious query keeps only those rows.

<figure data-figure="flag-test"></figure>

Three members come out right. Member 15 is gone, because the flag on a member's only posting can say 'N'. Nothing later in the query can bring back a row that `WHERE` has cut.

### Find the members with one posting

Member 15's row looks just like the 'N' rows we do want to cut. What sets it apart is that member 15 has no other posting. One row can't tell us that, so we count the rows of each member.

`GROUP BY member_id` makes a group for each member. `HAVING` is a filter that runs on groups, after the count.

<figure data-figure="only-posting"></figure>

### Keep a row that passes either test

Now each posting faces two tests. Is it flagged 'Y'? Is its member in that list? `OR` keeps the row when at least one answer is yes. The list comes from a subquery, a query inside the filter.

<figure data-figure="either-test"></figure>

Each member gets exactly one row. A member with several postings is not in the list, so only the flagged row passes, and there is exactly one of those. A member with one posting is in the list, so that row always passes.

Here is the whole query.

```sql
SELECT member_id, unit
FROM crew_postings
WHERE home_flag = 'Y'
   OR member_id IN (SELECT member_id
                    FROM crew_postings
                    GROUP BY member_id
                    HAVING COUNT(*) = 1);
```

### Don't add the two lists together

The same two rules can be written as two queries, one after the other. That goes wrong for a member who fits both.

<figure data-figure="glued"></figure>

`UNION` without `ALL` removes the copy, so it gives the right rows. It costs extra work to find the copies, and `OR` never makes one.

### In the interview

Say the two rules first, and name the member who breaks the simple filter: one posting, flagged 'N'. Then say how you will find members with one posting.

Test small tables by hand: one posting flagged 'N', one posting flagged 'Y', several postings where the flagged unit is not last by name, and an empty table. The columns are never NULL here. Ask what should happen if a member with several postings has no flag, because this query would leave that member out.

The query reads the table twice: once to count, once to filter. The list doesn't depend on the outer row, so the database can build it once. An index on `member_id`, a sorted list of its values, lets it count each member's rows without sorting them first. The outer query still reads every posting.

At mid level, get both rules into one filter. At senior level, also explain why `OR` can't return a row twice, and what each query does when the data breaks the promise of one flag.

### Check yourself

1. Which member does `WHERE home_flag = 'Y'` lose, and why are the other 'N' rows safe to cut?
2. Why does finding the only postings need `GROUP BY` and not just another test on the row?
3. Member 14 passes both tests. Why is there only one row for member 14?
4. Why does `UNION ALL` give member 14 twice?

## Group by member and choose the unit

One group for each member gives one row for each member from the start. Then we have to choose the unit inside each group. `MAX(unit)` is tempting, because it returns one value.

<figure data-figure="last-name"></figure>

Members 14 and 15 come out right only because they have one unit to choose from. We need the flag inside the `MAX`. A `CASE` does that: it returns one value or another, depending on a test.

<figure data-figure="one-group"></figure>

```sql
SELECT member_id,
       CASE WHEN COUNT(*) = 1 THEN MIN(unit)
            ELSE MAX(CASE WHEN home_flag = 'Y' THEN unit END)
       END AS unit
FROM crew_postings
GROUP BY member_id;
```

This reads the table once, not twice. Choose it when the table is large. The first query is shorter and reads more like the rule itself.

The two queries differ when the data breaks the promise of one flag. For a member with several postings and no flag, this one returns NULL as the unit, and the first returns no row. For a member with two flags, this one returns the flagged unit that is last by name, and the first returns both rows.
