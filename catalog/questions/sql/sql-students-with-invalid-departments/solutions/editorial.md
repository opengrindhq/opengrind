A cooking school wants to find pupils who point at a course group that no longer exists. A pupil with no group yet is a different case, and should not be on the list.

Here are the tables we follow to the end, with the answer worked out by hand.

<figure data-figure="find-lost"></figure>

The hard part is that we are looking for something that isn't there, and NULL can sit on both sides of the search.

## Filled-in group with no matching course group

### A plain join keeps the wrong pupils

The two tables share a `group_id`, so a join is the first idea. A plain `JOIN` keeps a pupil only when some group has the same number.

<figure data-figure="plain-join"></figure>

The join answers the opposite question: whose group does exist? We need a way to notice that nothing was found.

### Look for each pupil's group

Take one pupil at a time. Search `course_groups` for a row with the pupil's number, and see whether anything turns up. A query inside another query that does this is called a subquery:

```sql
SELECT 1 FROM course_groups g WHERE g.group_id = p.group_id
```

The `1` is a filler. We only care whether a row comes back, not what is in it.

The next picture writes out every comparison the subquery makes, then the number of groups each pupil finds.

<figure data-figure="compare-numbers"></figure>

The draft group does no harm here. Its NULL is never equal to a pupil's number, so it is simply not found.

### Ask for both things in WHERE

`NOT EXISTS (...)` is true when the subquery inside it finds no row. On its own it returns one pupil too many, so a second test checks that the pupil has a number at all.

<figure data-figure="both-tests"></figure>

### Why NOT IN returns nothing

`NOT IN` looks like a shorter way to say the same thing: keep the pupil whose number is not in the list of group numbers. Here is that test on the same pupils. Each middle column compares the pupil's number with one item of the list.

<figure data-figure="list-test"></figure>

One NULL in the list is enough to stop every pupil. A pupil in a listed group gets false, everyone else gets NULL, and nobody gets true.

### Taking the NULL out is only half a fix

The usual repair is to filter the list with `WHERE group_id IS NOT NULL`. It works on our pupils, but it still says nothing about a pupil with no number. The second school below shows when that matters.

<figure data-figure="mended-list"></figure>

`NOT IN` is correct with both guards: no NULL in the list, and `group_id IS NOT NULL` on the pupil. `NOT EXISTS` needs only the second, which the question asks for in plain words.

### The whole query

```sql
SELECT p.pupil_id, p.full_name
FROM pupils p
WHERE p.group_id IS NOT NULL
  AND NOT EXISTS (
    SELECT 1 FROM course_groups g
    WHERE g.group_id = p.group_id
  );
```

### In the interview

Say first which pupils count: the number is filled in, and no group has it. Then ask whether `group_id` can be NULL in each table. That question shows you know where the trap is.

Test it on small tables:

- a pupil with no group, who must stay out;
- a draft group with no number, which must not empty the result;
- only draft groups, or no groups at all, where every pupil with a number is returned;
- two pupils with the same name, each judged on their own number.

The query reads each pupil once and looks for one group. An index on `course_groups(group_id)` turns each search into a short lookup, and the search can stop at the first match. Without an index, a database may scan the groups for every pupil, or build a temporary lookup table first.

A mid-level answer writes both tests and explains why the unplaced pupil needs the second one. A senior answer also explains why `NOT IN` returns nothing here. It then suggests a foreign key, a rule in the database that stops a pupil from pointing at a group that doesn't exist.

### Check yourself

- Why can't a `WHERE` clause after the plain join bring Ben back?
- Which two pupils find no group, and what makes them different?
- Why does the draft group not affect `NOT EXISTS`?
- What does `NOT IN` give for Ben, and why does `WHERE` drop a row on NULL?
- When does the filtered list return a pupil who has no group?

## Left join and keep the unmatched

A `LEFT JOIN` keeps every pupil, matched or not. Where no group matches, it fills the group's columns with NULL, so a NULL in `g.group_id` marks a pupil with no group row. In the picture, `p` is the pupils table and `g` is the groups table.

<figure data-figure="left-rows"></figure>

```sql
SELECT p.pupil_id, p.full_name
FROM pupils p
LEFT JOIN course_groups g ON g.group_id = p.group_id
WHERE g.group_id IS NULL
  AND p.group_id IS NOT NULL;
```

Both tests belong in `WHERE`. If `p.group_id IS NOT NULL` moves into `ON`, it only decides which groups match. The left join still keeps Cal, and Cal is returned.

This form is handy while you explore: drop the `WHERE` and you see every pupil beside their group. Many databases run both queries the same way. Prefer `NOT EXISTS` for the final answer, because it says what we mean, and a group number that appears twice can't make extra rows along the way.
