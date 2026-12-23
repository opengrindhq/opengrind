A school wants its quiet pupils: the ones who sat at least one exam and never had the highest or lowest mark in any of them.

Here is a small school with two exams.

<figure data-figure="meet"></figure>

Judging one sitting is easy. The hard part is "in every exam they sat". That is a rule about all of a pupil's rows together, and no test on a single row can settle it.

## Find each exam's extremes, then leave out anyone who hit one

### Step 1: find two marks for each exam

A mark means nothing until we know its exam's highest and lowest marks, the exam's extremes. So we find those first. `GROUP BY exam_code` makes one group for each exam, and `MAX` and `MIN` give one row for each group.

<figure data-figure="extremes"></figure>

We name this result `bounds` with `WITH`, which lets a later part of the query read it like a table.

### Step 2: compare each mark with its own exam

The two marks now sit in one table and the sittings in another. A join on `exam_code` puts them side by side. Then a sitting is flagged when its mark equals either one.

<figure data-figure="own-exam"></figure>

The match on `exam_code` matters. The same number can be the highest mark in one exam and an ordinary mark in another.

### Step 3: let ties go together

It is tempting to sort each exam and take the first and last row. `ROW_NUMBER` does that: it numbers the rows of each exam in order, 1, 2, 3. But two equal marks still get two different numbers.

<figure data-figure="shared-top"></figure>

The rule is about the mark, not about a place in a list. So we compare with the mark.

### Step 4: leave small exams in

An exam with one or two sittings looks like a special case. Some queries skip it, because it has no middle. That loses the flags it should give.

<figure data-figure="small-exams"></figure>

With one sitting, there is only one mark to compare with.

<figure data-figure="lone-sitting"></figure>

An exam where everyone got the same mark works the same way. That mark is both the highest and the lowest, so every pupil in it is flagged.

### Step 5: go from sittings to pupils

Each sitting is judged, but the answer is about pupils. Keeping the rows that say "between" looks right, and it isn't: one middle mark says nothing about the pupil's other exams.

<figure data-figure="whole-pupil"></figure>

"Never flagged in any exam" is hard to check on one row. "Flagged at least once" is easy, because one row proves it. So we collect the pupils who must go, and call that list `flagged`.

### Step 6: keep pupils who sat something and have no flag

Now we start from `pupils` and ask two questions about each one. `EXISTS` is true when the query inside it finds at least one row. `NOT EXISTS` is true when it finds none.

<figure data-figure="two-tests"></figure>

A pupil with no sittings can't be flagged, so `NOT EXISTS` alone lets that pupil in. The task asks for pupils who sat at least one exam, and that needs its own test.

### The whole query

```sql
WITH bounds AS (
  SELECT exam_code, MAX(mark) AS top_mark, MIN(mark) AS low_mark
  FROM sittings
  GROUP BY exam_code
),
flagged AS (
  SELECT DISTINCT s.pupil_id
  FROM sittings s
  JOIN bounds b ON b.exam_code = s.exam_code
  WHERE s.mark = b.top_mark OR s.mark = b.low_mark
)
SELECT p.pupil_name
FROM pupils p
WHERE EXISTS (SELECT 1 FROM sittings s WHERE s.pupil_id = p.pupil_id)
  AND NOT EXISTS (SELECT 1 FROM flagged f WHERE f.pupil_id = p.pupil_id);
```

The last part reads `pupils` once and never joins it, so each pupil gives at most one row. Two quiet pupils with the same name give two rows, as they should.

### In the interview

Say the turn first: a pupil is out if any one sitting is a highest or lowest mark. Then say that ties count for everyone who shares the mark, and that a pupil with no sittings needs a separate test.

Test small tables by hand: two pupils sharing the highest mark, an exam with two sittings, an exam with one, an exam where all marks are equal, a pupil who sat nothing, and a pupil who is in the middle of one exam and the top of another. `mark` is never NULL here. If it could be, `MAX` and `MIN` would skip the NULL, and the comparison would never flag that sitting. You would have to ask whether such a sitting counts as sitting the exam.

The query reads `sittings` once for the bounds and once to flag. An index on `(exam_code, mark)` keeps each exam's marks in order, so its highest and lowest are at the two ends. An index on `pupil_id` lets `EXISTS` find a pupil's sittings without reading the whole table.

At mid level, get the ties, the match on the exam and the pupil with no sittings right. At senior level, also explain why "in every exam" becomes "not flagged in any", and what each index saves.

### Check yourself

1. In step 1, why is one highest mark for each exam enough, even when two pupils share it?
2. In step 2, what goes wrong if the marks are compared without matching `exam_code`?
3. In step 3, which pupil does `ROW_NUMBER` miss, and why?
4. In step 4, why can nobody in an exam with two sittings be returned?
5. In step 5, why is one middle mark not enough to keep a pupil?
6. In step 6, which pupil passes `NOT EXISTS` but fails `EXISTS`?

## Count the extreme sittings for each pupil

We can also count. Join every sitting to its pupil and to its exam's two marks, and make one group for each pupil. In each group, add 1 for a sitting that is a highest or lowest mark, and 0 for any other. A quiet pupil has a total of 0.

```sql
WITH bounds AS (
  SELECT exam_code, MAX(mark) AS top_mark, MIN(mark) AS low_mark
  FROM sittings
  GROUP BY exam_code
)
SELECT p.pupil_name
FROM pupils p
JOIN sittings s ON s.pupil_id = p.pupil_id
JOIN bounds b ON b.exam_code = s.exam_code
GROUP BY p.pupil_id, p.pupil_name
HAVING SUM(CASE WHEN s.mark = b.top_mark OR s.mark = b.low_mark THEN 1 ELSE 0 END) = 0;
```

`HAVING` filters groups after they are added up, so it can test the total. A pupil who sat nothing matches no sitting in the join and has no group, so no second test is needed.

It is shorter, and it is the better choice when the rule is about how many: "at most one highest or lowest mark" only changes the last test, from `= 0` to `<= 1`. The first query says the rule more directly, and each part can be run and checked on its own.
