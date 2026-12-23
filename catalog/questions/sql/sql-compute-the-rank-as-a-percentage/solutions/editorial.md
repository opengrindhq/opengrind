A choir auditions singers for its voice parts. For each singer we want a percentile: the share of the others in the same part who scored lower.

<figure data-figure="auditions"></figure>

The percentile is one count divided by another. The hard part is getting both counts right when singers tie, and when a singer is alone in a part.

## Rank inside each part and turn the rank into a share

### Rank the scores inside each part

We need the number of lower scores for every singer, and a rank already holds it.

A window function computes a value for each row from a group of related rows, and it keeps every row. `PARTITION BY voice_part` makes one group for each part. `ORDER BY score` inside `OVER` sorts each group from the lowest score up. `RANK` then numbers the rows, and equal scores share a number.

<figure data-figure="ranked"></figure>

The first rank is 1, with nobody below it. So the rank minus one is the number of singers who scored lower.

### Pick the function that counts singers

Three functions number the rows of a list, and they differ only after a tie. Take alto, where two singers share a score and one singer is above them. The same colour means the same score.

<figure data-figure="ties"></figure>

Only `RANK` counts the singers below. `ROW_NUMBER` counts a tied singer as lower, and `DENSE_RANK` counts a tie as one singer.

### Divide by the others

The second count is the number of other singers in the part. That is the size of the part minus one.

<figure data-figure="divided"></figure>

`PERCENT_RANK` is a window function that does this whole sum. Its definition is the rank minus one, divided by the rows in the list minus one, and it returns 0 for a list of one row. That is exactly the question's rule.

If you write the division by hand, a part with one singer needs its own `CASE`. SQLite gives `NULL` when it divides by zero, and some other databases stop with an error.

### Avoid two more slips in the division

A division written by hand can go wrong in two more ways. Whole numbers drop the fraction, and the part's size counts the singer too. Both show in alto.

<figure data-figure="slips"></figure>

`PERCENT_RANK` avoids both, because it always returns a real number and always leaves the singer out.

### Round and sort

The `ORDER BY` inside `OVER` only decides the ranks. The rows of the result need an `ORDER BY` of their own, at the end of the query.

<figure data-figure="answer"></figure>

Here is the whole query.

```sql
SELECT audition_id,
       voice_part,
       ROUND(PERCENT_RANK() OVER (PARTITION BY voice_part ORDER BY score), 2) AS percentile
FROM choir_auditions
ORDER BY voice_part, audition_id;
```

### In the interview

Say the two counts first: the others in the part who scored lower, and all the others in the part. Then say that the rank minus one is the first count, even with ties. If you know `PERCENT_RANK`, give its formula too, so the interviewer sees you know what it divides.

Test it on small tables: a tie with a singer above it, a tie at the top, and a part with one singer. An empty table gives no rows. No column holds `NULL`. If a score could be missing, SQLite would sort it lowest and count it as a lower score, so it would need a rule.

The query reads the table once and sorts it by part and score. An index on `voice_part, score` can hand the rows over in that order and save the sort. The final sort by `audition_id` stays. A mid-level answer gets ties and the lone singer right. A senior answer also says why `DENSE_RANK` fails, and what the index saves.

### Check yourself

- Why is the rank minus one the number of lower scores, even after a tie?
- Two singers tie and one singer scores above them. What do `ROW_NUMBER` and `DENSE_RANK` get wrong?
- What does a division by hand give for a part with one singer, and what does `PERCENT_RANK` give?
- Why does the top singer get less than 1 when you divide by the size of the part?
- Why does the query need two `ORDER BY` clauses?

## Count the lower scores and the others for each singer

This is the count we did by hand for Ada, written as SQL. For each audition, one subquery counts the lower scores in the part, and another counts the other singers. The `CASE` answers for a part with one singer before anything is divided.

```sql
SELECT a.audition_id,
       a.voice_part,
       ROUND(
         CASE
           WHEN (SELECT COUNT(*) FROM choir_auditions o
                 WHERE o.voice_part = a.voice_part AND o.audition_id <> a.audition_id) = 0 THEN 0.0
           ELSE 1.0 * (SELECT COUNT(*) FROM choir_auditions l
                       WHERE l.voice_part = a.voice_part AND l.score < a.score)
                    / (SELECT COUNT(*) FROM choir_auditions o
                       WHERE o.voice_part = a.voice_part AND o.audition_id <> a.audition_id)
         END, 2) AS percentile
FROM choir_auditions a
ORDER BY a.voice_part, a.audition_id;
```

It beats the ranking where window functions are missing, or when the rule changes to one no function covers. It costs more on big tables. With no index, each subquery reads the whole table again for every singer. An index on `voice_part, score` keeps it inside one part, but it still reads the rows it counts.
