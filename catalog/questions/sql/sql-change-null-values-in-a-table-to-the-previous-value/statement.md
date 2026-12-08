A lighthouse keeps a log of the oil in its lamp tank. Each row of `lamp_checks` is one check. `check_no` numbers the checks in the order they were made, and no two checks share a number. `oil_level` is the number of litres read from the gauge at that check. It is NULL when the gauge was not read at that check.

For every check, give `filled_level`. If the check has a reading, `filled_level` is that reading. If the check has no reading, `filled_level` is the reading of the nearest earlier check, in `check_no` order, that has one. Where several checks in a row have no reading, each of them takes the same earlier reading. If no earlier check has a reading, `filled_level` is NULL. Give readings exactly as stored, with no rounding. An empty log gives no rows.

## Output

Two columns, `check_no` and `filled_level`, with one row for each check. The rows are in ascending order of `check_no`.
