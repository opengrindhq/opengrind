A lighthouse logs the oil in its lamp tank. Each row of `lamp_checks` is one check. `check_no` gives the order of the checks, and no two checks share a number. `oil_level` is the reading in litres. It is NULL if nobody read the gauge at that check.

For every check, return `filled_level`:

- If the check has a reading, use that reading. A reading of 0 counts as a reading.
- If it has none, use the reading of the nearest earlier check that has one, however many checks back that is.
- If no earlier check has a reading, return NULL.

Do not round the readings. If the table is empty, return no rows.

## Output

Two columns, `check_no` and `filled_level`, with one row for each check. Sort the rows by `check_no`, smallest first.
