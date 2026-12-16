A library has several branches, and each branch pays its librarians different amounts. We want everyone who earns one of their own branch's three highest pay amounts.

<figure data-figure="tables"></figure>

Two librarians can earn the same pay, and they count as one amount. So "top three" counts amounts, not people. That is the whole difficulty, and three look-alike functions get it wrong or right.

## Rank the amounts inside each branch

### Give each branch its own list

First join the librarians to their branch, so each row has a branch name. Then we need a number for each librarian that depends on the other librarians of the same branch.

A window function does this. It computes a value for every row from a group of related rows, and it keeps every row. `PARTITION BY branch_id` splits the rows into one list per branch. `ORDER BY annual_pay DESC` inside `OVER` puts the highest pay first in each list.

<figure data-figure="partitions"></figure>

The colours are the lists. Riverside and Hilltop each get their own, and no row has been merged away. A `GROUP BY` could not do this, because it would collapse each branch to one row.

### Number a tie three ways

Now we need a number for each row, so we can keep the first three. Three functions number rows inside a list, and they differ only on ties. Take Northside, where two librarians share the top pay. Rows of one colour are on one amount.

`ROW_NUMBER` gives every row its own number, even when the pay is equal.

<figure data-figure="count-people"></figure>

Ola Gray and Ivo Chen use up the numbers one and two. Raj Dutt is on only the third amount, yet gets number four. Keeping numbers up to three cuts Raj, and the red outline marks that row. This counts people, not amounts.

`RANK` gives equal pay the same place, which is closer.

<figure data-figure="gap-after-tie"></figure>

The two on top are both first. But the next place is skipped, so Pia Moss is third and Raj Dutt is fourth. Raj is cut again, because `RANK` leaves a gap after a tie.

`DENSE_RANK` gives equal pay the same place and leaves no gap.

<figure data-figure="one-per-amount"></figure>

Now the places are the amounts: first, first, second, third. Raj Dutt is third and stays. A place from `DENSE_RANK` is a pay level, which is what the question counts.

### Keep the first three levels

We want to filter on the level, but a `WHERE` cannot see it. The database applies `WHERE` before it computes window functions. So we compute the level in a `WITH`, a named step that runs first, and filter in the query that reads it.

<figure data-figure="levels"></figure>

Back on the first example, Riverside has four levels. Ben Ayala sits on the fourth, so only Ben is left out, outlined in red. Hilltop has two levels and three librarians, so all three stay, and Lia Park and Sam Reyes share the top level. A branch with fewer than three levels needs no special rule.

### Start from the librarians

A common slip is to start from `branches` with a `LEFT JOIN`, so no branch is lost. That keeps too much.

<figure data-figure="blank-row"></figure>

A branch with no librarians still gives one row, with `NULL` for the name and pay. That row is the only one in its list, so it takes the first level and slips into the result. The statement says such a branch must not appear. Start from `librarians` and use a plain `JOIN`: a branch with nobody in it then has no rows.

Here is the whole query.

```sql
WITH levels AS (
  SELECT b.branch_name,
         l.full_name AS librarian_name,
         l.annual_pay,
         DENSE_RANK() OVER (PARTITION BY l.branch_id ORDER BY l.annual_pay DESC) AS pay_level
  FROM librarians AS l
  JOIN branches AS b ON b.branch_id = l.branch_id
)
SELECT branch_name, librarian_name, annual_pay
FROM levels
WHERE pay_level <= 3
ORDER BY branch_name, annual_pay DESC, librarian_name;
```

On the first example it returns these rows.

<figure data-figure="answer"></figure>

### In the interview

Say the rule before you write anything: the cutoff counts pay amounts, so people on one amount stay or go together. Then name the function and say why the other two fail on a tie.

Test it on small tables. Try a branch where two people share the top pay, a branch with fewer than three amounts, a branch with nobody in it, and two librarians with the same name. No column holds `NULL`, but a missing pay would need its own rule.

The query reads each librarian once and sorts them by branch and pay. An index on branch and pay can remove that sort. A mid-level answer gets the ties right. A senior answer also says why `RANK` fails, and what an index changes.

### Check yourself

- What does `PARTITION BY` do that `GROUP BY` does not?
- On a branch with two people on the top pay, what does `ROW_NUMBER` give the next amount? What does `RANK` give it? What does `DENSE_RANK` give it?
- Why can the filter on the level not sit in the same `SELECT` as the window function?
- Why does a `LEFT JOIN` from `branches` break a branch with no librarians?

## Count the higher amounts

Instead of ranking, ask each librarian a question: how many different pay amounts in my branch are above mine? A librarian stays when the answer is under three. Equal pay gives equal counts, so ties stay together on their own.

```sql
SELECT b.branch_name,
       l.full_name AS librarian_name,
       l.annual_pay
FROM librarians AS l
JOIN branches AS b ON b.branch_id = l.branch_id
WHERE (
  SELECT COUNT(DISTINCT higher.annual_pay)
  FROM librarians AS higher
  WHERE higher.branch_id = l.branch_id
    AND higher.annual_pay > l.annual_pay
) < 3
ORDER BY b.branch_name, l.annual_pay DESC, l.full_name;
```

It beats the ranking where window functions are missing. It costs more on big tables, because it rescans the branch for every librarian unless an index on branch and pay helps.
