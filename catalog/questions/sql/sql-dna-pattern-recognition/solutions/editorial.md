A lab stores each DNA sample as a text of letters. For every sample we want four flags, each 1 for yes or 0 for no. Only capitals count. A codon is a group of three letters.

<figure data-figure="wanted"></figure>

Each flag is one small test. The hard part is saying where in the text its letters must be: at the front, at the very end, or anywhere.

## Whole-string pattern tests

There is one table, and each row gives one row back. So all the work is in `SELECT`, one flag at a time, on the same six samples.

### Hold ATG to the front

SQLite can compare a text with a pattern, using `GLOB`. The pattern describes the whole text, from its first letter to its last. A `*` in it stands for any letters, or none.

<figure data-figure="front"></figure>

The start codon counts only when nothing comes before it. We say so by leaving out the first `*`. A `CASE` then writes 1 when the test is true and 0 when it isn't.

```sql
CASE WHEN sequence GLOB 'ATG*' THEN 1 ELSE 0 END
```

### Hold the stop codon to the end

The end works the same way, the other way round: the `*` goes in front, and nothing follows the codon. Three codons count as a stop.

<figure data-figure="end"></figure>

Sample `ATGA` gets both flags. Its start codon is `ATG` and its stop codon is `TGA`, and they share two letters. That is fine, because each flag is a test of its own.

### Look for ATAT anywhere

`ATAT` may be at any place in the text. So this pattern has a `*` on both sides.

<figure data-figure="stars"></figure>

The flag says whether `ATAT` is there, not how often. `ATATAT` holds it twice, with two letters shared, and still gets a single 1.

### Look for GGG, not for three G's

It is tempting to count the G's and ask for three or more.

<figure data-figure="run"></figure>

A longer run needs nothing extra. Four G's in a row contain three in a row, so the same pattern finds them.

### Compare capitals exactly

A small `atg` is not a start codon here, so the test must tell small letters from capitals. Most people know `LIKE` better than `GLOB`. It uses `%` where `GLOB` uses `*`, but in SQLite it also ignores capitals.

<figure data-figure="capitals"></figure>

`GLOB` is not standard SQL, and many databases don't have it. In some of them `LIKE` already compares capitals exactly, so check yours.

### Keep every sample

The four tests are ready. One question is left: which samples come back?

<figure data-figure="every-sample"></figure>

An empty sequence needs no special case. None of the patterns can match it, so its four flags are 0. Here is the whole query.

```sql
SELECT sample_id,
       CASE WHEN sequence GLOB 'ATG*' THEN 1 ELSE 0 END AS starts_atg,
       CASE WHEN sequence GLOB '*TAA' OR sequence GLOB '*TAG' OR sequence GLOB '*TGA' THEN 1 ELSE 0 END AS ends_stop,
       CASE WHEN sequence GLOB '*ATAT*' THEN 1 ELSE 0 END AS has_atat,
       CASE WHEN sequence GLOB '*GGG*' THEN 1 ELSE 0 END AS has_g_run
FROM dna_samples
ORDER BY sample_id;
```

### In the interview

Say first where each pattern must be: the front, the end, or anywhere. Then say that a sample with no pattern still gets a row.

Test it on short texts. Try each codon in the middle, `ATG` alone, `TAA` alone, two letters and an empty text. Add a small `atg` and G's with other letters between them. `sequence` is never `NULL` here. If it could be, the test would give `NULL`, and `CASE` would take the `ELSE` and write 0.

The query reads every row once and reads through its letters a few times. No index can save that work, because every sample is in the result. `sample_id` is the primary key, so the rows are already stored in the right order and there is no sort.

At mid level, get the two ends, the run of G's and the capitals right. At senior level, also say what changes if only the samples that start with `ATG` are wanted. An index on `sequence` keeps those texts side by side, so the database can go straight to them. It can't do that for `ATAT` in the middle. For that search on a huge table, work out the flag once, when the sample is saved, and store it.

### Check yourself

1. Which sample goes wrong with `'*ATG*'`, and what does taking away the first `*` change?
2. Where is the `*` in the three tests for `ends_stop`, and why are they joined with `OR`?
3. In `'*ATAT*'`, what does each `*` take from `ATGATATAA`?
4. Two samples have the same number of G's. Why does only one get `has_g_run`?
5. What does `LIKE` do with `atgCCGGGG`, and why is it wrong here?
6. Which samples would a `WHERE` lose?

## Fixed-position checks on the ends

We can also cut out the letters we care about and compare them. `substr(sequence, 1, 3)` gives the first three letters. In SQLite a negative start counts from the end, so `substr(sequence, -3)` gives the last three. `instr` gives the place where a text is found, or 0 when it isn't there.

```sql
SELECT sample_id,
       CASE WHEN substr(sequence, 1, 3) = 'ATG' THEN 1 ELSE 0 END AS starts_atg,
       CASE WHEN substr(sequence, -3) IN ('TAA', 'TAG', 'TGA') THEN 1 ELSE 0 END AS ends_stop,
       CASE WHEN instr(sequence, 'ATAT') > 0 THEN 1 ELSE 0 END AS has_atat,
       CASE WHEN instr(sequence, 'GGG') > 0 THEN 1 ELSE 0 END AS has_g_run
FROM dna_samples
ORDER BY sample_id;
```

All of these compare capitals exactly. A text of two letters gives back those two letters, which equal no codon, so its flags are 0.

This one reads closer to the question, and `IN` lists the three stop codons in one test. Choose it when you find the stars hard to read, or when your database has no `GLOB`. The names of the functions differ a little between databases.
