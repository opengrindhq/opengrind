A school keeps one row for each class listing. For each tutor, we want the number of different subjects they teach.

Take seven listings by three tutors: Kofi, Lena and Noor.

<figure data-figure="by-hand"></figure>

Two things make this hard. Kofi's Algebra fills several rows but is one subject. Noor has a listing with no subject, so Noor must appear with 0.

## Count the different subjects in each tutor group

### Step 1: make one group for each tutor

We want one row for each tutor, so we group the listings with `GROUP BY tutor`. The first count to try is `COUNT(*)`, which counts the rows of each group.

<figure data-figure="count-rows"></figure>

Every number is too big. `COUNT(*)` counts repeated subjects, and it counts listings that have no subject. We fix these one at a time, starting with the NULLs.

### Step 2: see why WHERE loses a tutor

The first idea is to remove the listings with no subject before counting. That is `WHERE subject IS NOT NULL`.

<figure data-figure="where-first"></figure>

Lena is now right, which makes the mistake easy to miss. But Noor is gone, and no later clause can bring Noor back.

### Step 3: let the count skip the NULLs

So we keep every listing and change what we count. `COUNT(*)` counts rows. `COUNT(subject)` counts only the rows whose `subject` is not NULL.

<figure data-figure="count-column"></figure>

The listings decide which tutors appear, and the subjects decide the number. Only Kofi's repeats are left to fix.

### Step 4: count each subject once

`COUNT(DISTINCT subject)` counts the different values in a group. It skips NULL too, so step 3 still holds.

<figure data-figure="count-once"></figure>

DISTINCT works inside one group at a time. Kofi and Lena both teach Algebra, and each of them gets it counted once.

### Step 5: count the right column, as it is

Two other queries look almost the same and give wrong numbers. The first counts the different departments instead of the subjects.

<figure data-figure="departments"></figure>

A subject taught in two departments is still one subject. The second replaces each NULL with a word before counting.

<figure data-figure="placeholder"></figure>

Here the NULL is useful: it is what tells the count to skip the row.

### The whole query

The query groups the listings by tutor and counts each tutor's different subjects.

```sql
SELECT tutor, COUNT(DISTINCT subject) AS subject_count
FROM class_listings
GROUP BY tutor
ORDER BY tutor;
```

Each tutor has one row in the result, so `ORDER BY tutor` fixes the whole order.

### In the interview

Say first what one row of the table is: a listing, not a subject. Then say what a tutor with no subject set should show. Both answers come before any SQL.

Test four small tables by hand:

- a tutor with one subject in two departments;
- a tutor with a subject and a NULL;
- a tutor with only NULLs, who shows 0;
- an empty table, which gives no rows because there is no tutor to group.

The query reads every listing once. The database then sorts or hashes the rows to bring each tutor's subjects together. An index on `class_listings(tutor, subject)` already holds them in that order, so the database can answer from the index alone, with no sort.

At mid level, get the repeats and the NULLs right. At senior level, also explain why a filter in `WHERE` loses Noor, and what the index saves.

### Check yourself

1. In step 1, what are the two reasons that `COUNT(*)` is too big?
2. In step 2, at which clause does Noor disappear?
3. In step 3, why does Noor show 0 instead of going missing?
4. In step 4, why is Algebra counted for both Kofi and Lena?
5. In step 5, what does the count do with a word that it doesn't do with NULL?

## Reduce to tutor and subject pairs first

The other way removes the repeats before it counts. An inner query keeps each pair of tutor and subject once, and the outer query groups those pairs by tutor and counts their subjects.

<figure data-figure="pairs-first"></figure>

The outer count must be `COUNT(pairs.subject)`, since the pairs with NULL are still there.

```sql
SELECT pairs.tutor AS tutor, COUNT(pairs.subject) AS subject_count
FROM (SELECT DISTINCT tutor, subject FROM class_listings) pairs
GROUP BY pairs.tutor
ORDER BY pairs.tutor;
```

It gives the same answer in two steps, so the first query is better here. This one wins when you need the pairs themselves, for example to join each subject to another table before counting.
