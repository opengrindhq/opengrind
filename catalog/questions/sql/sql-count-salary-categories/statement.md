A credit union keeps one row for each member in `members`. `household_income` is the member's yearly income in whole pounds, or NULL when the member has not declared one.

Each declared income falls in one of three bands:

- `low`: below 30000
- `average`: from 30000 to 60000, both included
- `high`: above 60000

Count the members in each band. A member with a NULL income is in no band and is not counted.

Every band must appear, with a count of 0 when no member is in it. This also holds when the table is empty.

## Output

Two columns, `band` and `member_count`, and exactly three rows: one each for `low`, `average` and `high`. The rows can come in any order.
