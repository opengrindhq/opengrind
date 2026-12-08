A music school keeps one row for each pupil in `pupils`. Each row is one pupil. `pupil_name` is unique across the table. `home_district` is one of `harbour`, `hillside` or `riverside`. Any of the three districts can have no pupils at all. No column is ever NULL.

Make one list for each district, using the names of its pupils. Sort each list by `pupil_name` in plain text order, as SQLite sorts text by default. Capital letters come before small letters, and a name that starts a longer name comes first.

Line the lists up by position. Position 1 holds the first name of each list, position 2 the second, and so on. When a list has run out, its cell at that position is NULL. A district with no pupils still has its column, and every cell in it is NULL. Positions run from 1 up to the length of the longest list. If the table is empty, nothing is returned.

## Output

Four columns: `position`, `harbour`, `hillside` and `riverside`. The value in `position` is the number 1, 2, 3 and so on. One row for each position, in ascending order of `position`. Each district column holds the name at that position in that district, or NULL when that district has run out.
