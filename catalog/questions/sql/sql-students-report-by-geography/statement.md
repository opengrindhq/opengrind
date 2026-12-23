Each row of `pupils` is one pupil of a music school. No two pupils have the same `pupil_name`. `home_district` is always `harbour`, `hillside` or `riverside`, and a district can have no pupils. No column is ever NULL.

Make a report with one column for each district. Each column lists the names of that district's pupils, sorted by `pupil_name`. Row 1 holds the first name of each district, row 2 the second, and so on. The names on one row have nothing else in common.

When a district has no more names, its cell is NULL. A district with no pupils keeps its column, with NULL in every row. The report has as many rows as the longest list has names. If the table is empty, return no rows.

Names sort as SQLite sorts text by default, with capital letters before small ones.

## Output

Four columns, in this order: `position`, `harbour`, `hillside` and `riverside`. `position` is the row's number, starting at 1. Order the rows by `position`, lowest first.
