A health program keeps each person's codes in one text, with a space between them. We want the ids of the people who have a code that starts with `DIAB1`.

<figure data-figure="wanted"></figure>

The hard part is finding where a code starts. Every later code has a space in front of it, but the first code has nothing.

## Put a space in front, then look for a space and DIAB1

There is one table and one filter, so all the work is in the `WHERE` test. We start with a loose test and change it one piece at a time, on the same five rows.

### Compare capitals exactly

First, look for `DIAB1` anywhere in the text. SQLite has two operators that match text against a pattern: `LIKE` and `GLOB`.

<figure data-figure="capitals"></figure>

Here `diab1` is a different code from `DIAB1`, so we use `GLOB`. It is SQLite's own operator. In some other databases `LIKE` already compares capitals exactly, so check yours.

### Find the start of a code

`XDIAB1` contains `DIAB1` but does not start with it. So `DIAB1` must sit at the start of a code. Two patterns come to mind.

<figure data-figure="position"></figure>

Each test finds the code that the other misses. The first code sits at the start of the text, and every later code sits after a space.

### Give the first code a space too

One pattern could do both jobs if every code had a space before it. Only the first code lacks one, so we add it. In SQLite, `||` joins two texts. The picture calls the longer text `padded`.

<figure data-figure="padded"></figure>

Every result now agrees with the one we worked out by hand. The added space can't make a false match, because it stands exactly where the first code starts.

### Leave the end open

It is tempting to add a space after `DIAB1` as well, so that the pattern matches one whole code. Here is what each part of our pattern matches, and what the longer pattern does.

<figure data-figure="pieces"></figure>

The question asks for codes that start with `DIAB1`, so anything may follow it.

### Keep the rows where the test is true

We still have to deal with the blank form.

<figure data-figure="answer"></figure>

An empty text needs no special case either. With the space in front it is a single space, which has no `DIAB1` in it.

Here is the whole query.

```sql
SELECT enrollee_id
FROM enrollees
WHERE (' ' || diagnosis_codes) GLOB '* DIAB1*'
ORDER BY enrollee_id;
```

### In the interview

Say first what counts as a match: the code starts with `DIAB1`, wherever it is in the list, with the same capitals. Then say that the first code is the special case, because no space comes before it.

Test it on small lists: `DIAB1` first, second and last, then `XDIAB1`, `DIAB10` and `diab1`. Add a `NULL`, an empty text and a list with `DIAB1` in it twice. The last one still gives one row, because `WHERE` tests each enrollee once.

The query reads every row and searches every list. A normal index on `diagnosis_codes` sorts the lists by how they begin, so it can't lead to a code in the middle.

At mid level, get the first code, the longer code and the capitals right. At senior level, also offer a better table: one row for each enrollee and code. An index on the code then goes straight to the codes that start with `DIAB1`. An enrollee can match twice there, so that query needs `DISTINCT`.

### Check yourself

1. Why does `LIKE` let `diab1` in, and what does `GLOB` do differently?
2. Which enrollee does `GLOB 'DIAB1*'` miss, and which does `GLOB '* DIAB1*'` miss without the added space?
3. Why does one added space fix the first code and still keep `XDIAB1` out?
4. What goes wrong if the pattern also asks for a space after `DIAB1`?
5. What does the test give for a blank form, and what does `WHERE` do with it?

## The list starts with DIAB1, or a space comes before it

We can also leave the list as it is and use both tests from "Find the start of a code". A row stays if either one is true: the text starts with `DIAB1`, or a space and `DIAB1` appear somewhere in it.

```sql
SELECT enrollee_id
FROM enrollees
WHERE substr(diagnosis_codes, 1, 5) = 'DIAB1'
   OR instr(diagnosis_codes, ' DIAB1') > 0
ORDER BY enrollee_id;
```

`substr` takes the first five characters. `instr` gives the place where a text is found, or 0 if it isn't there. Both compare capitals exactly. For a blank form both tests are `NULL`, so the row is left out.

This one needs no pattern and no added space, so it suits someone who finds the stars hard to read. It writes the code twice, though, so a change to one test is easy to forget in the other. It reads every row too.
