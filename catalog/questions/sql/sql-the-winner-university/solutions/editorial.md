Two universities ran the same contest, and each keeps its own table of exam scores. The one with more students at 90 or above wins.

Here is a small contest.

<figure data-figure="meet"></figure>

Comparing two numbers is easy. The hard part is getting the right two numbers, because a row is an exam and we have to count students.

## Count each table, then compare the two counts

### Step 1: keep the exams that pass

Most of these exams should count, but not all. A student needs 90 or more, so we filter each table with `WHERE score >= 90`. The picture puts both tables in one list to save space; the query filters each on its own.

<figure data-figure="cut-off"></figure>

"At least 90" includes 90 itself. With `>` instead, one student disappears and the contest looks level.

### Step 2: count students, not exams

One Marlow student passed several exams. If we count the rows that are left, that student counts several times.

<figure data-figure="exams-or-students"></figure>

`COUNT(DISTINCT student_id)` looks at the ids and counts each different one once. The ids are only compared inside one table, so it doesn't matter that both universities use the same numbers.

### Step 3: always get a number

We need a count for each university, even when nobody passed. It is tempting to stack the passing rows of both tables and use `GROUP BY`, which makes one output row for each university. That fails on a contest like this one, where nobody at Marlow passes.

<figure data-figure="always-a-number"></figure>

The grouped result has a row for Ferncliff only. A query that looks for both rows to compare them finds no pair, so it returns no winner at all.

So we write one count for each table and leave out `GROUP BY`. Each query then returns exactly one row. This also covers a table with no rows at all: its count is 0.

### Step 4: compare on one row

We name the two counts with `WITH`, which gives a query a name we can use later. In each one, the student count is the column `n`. Each is a table with one row. Listing both in `FROM` pairs every row of one with every row of the other, and one times one is one row.

A `CASE` then picks the name.

<figure data-figure="compare"></figure>

### Step 5: leave a tie to ELSE

Equal counts must give `No Winner`. A single `>=` test with everything else going to Marlow looks shorter, but it has no place for a tie.

<figure data-figure="level-counts"></figure>

Two strict tests leave only one case for `ELSE`, and that case is a tie.

### The whole query

```sql
WITH ferncliff AS (
  SELECT COUNT(DISTINCT student_id) AS n
  FROM ferncliff_scores
  WHERE score >= 90
),
marlow AS (
  SELECT COUNT(DISTINCT student_id) AS n
  FROM marlow_scores
  WHERE score >= 90
)
SELECT CASE
         WHEN ferncliff.n > marlow.n THEN 'Ferncliff'
         WHEN marlow.n > ferncliff.n THEN 'Marlow'
         ELSE 'No Winner'
       END AS winner
FROM ferncliff, marlow;
```

### In the interview

Say first that a row is an exam, so you will count different students. Then say that each university needs a number even when nobody passes.

Test five small contests by hand: a score of exactly 90, a student with several passing exams, a university where nobody passes, two empty tables, and a tie above zero. Neither column can be NULL here. If `score` could be NULL, the filter would drop that row, because a comparison with NULL is never true. A NULL `student_id` would not be counted either.

The query reads each table once. An index on `(score, student_id)` lets the database go straight to the scores of 90 and above, and it finds the student ids in the index too. That helps most when few exams pass. The comparison itself touches one row.

At mid level, get the cut-off, the different students and the tie right. At senior level, also explain why a count without `GROUP BY` can't lose a university, and what the index saves.

### Check yourself

1. In step 1, which student does `>` lose, and what does the contest look like then?
2. In step 2, why does counting rows make Marlow win?
3. In step 3, why does the grouped query return no winner, when the count for each table gives 0?
4. In step 4, why does listing both counts in `FROM` give exactly one row?
5. In step 5, when does `CASE` reach `ELSE`?

## Two counts inside one CASE

A query that returns one row and one column can stand where a value goes. So both counts can go straight into the `CASE`, with no `WITH` and no `FROM`.

```sql
SELECT CASE
         WHEN (SELECT COUNT(DISTINCT student_id) FROM ferncliff_scores WHERE score >= 90)
            > (SELECT COUNT(DISTINCT student_id) FROM marlow_scores WHERE score >= 90) THEN 'Ferncliff'
         WHEN (SELECT COUNT(DISTINCT student_id) FROM marlow_scores WHERE score >= 90)
            > (SELECT COUNT(DISTINCT student_id) FROM ferncliff_scores WHERE score >= 90) THEN 'Marlow'
         ELSE 'No Winner'
       END AS winner;
```

It gives the same answer, because each count still returns one row over any table. But each count is written twice, so a new cut-off means four edits, and the database may run each count twice. It suits a quick check where only one comparison is needed. For anything you keep, name the counts first.
