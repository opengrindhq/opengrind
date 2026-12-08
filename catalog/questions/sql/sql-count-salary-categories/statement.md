A credit union keeps one row for each member in `members`. `household_income` is the member's yearly income in whole pounds. It is NULL when the member has not declared an income. Two members can have the same income.

Each member with a declared income falls into exactly one of three bands. An income below 30000 is in the band `low`. An income from 30000 up to and including 60000 is in the band `average`. An income above 60000 is in the band `high`.

A member whose income is NULL is in no band, so that member is not counted at all.

Count the members in each band. Every band must appear in the result, even when no member falls in it, and its count is then 0. This also holds when the table is empty.

## Output

Two columns, `band` and `member_count`. There are exactly three rows, one for each of `low`, `average` and `high`. The rows can come in any order.
