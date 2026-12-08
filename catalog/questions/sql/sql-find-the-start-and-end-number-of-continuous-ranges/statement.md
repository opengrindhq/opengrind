A lab keeps a log of readings. Each row of `logged_ids` is one logged reading. `log_id` is a whole number, unique and never NULL. `station` is the station that wrote the reading, and it is never NULL. The table can be empty.

A run is a block of log ids that go up one at a time with no id missing between them. A run can be a single id. Two runs are separate when at least one id between them is missing from the table, so a single missing id is enough to split two runs. Runs are as long as they can be: no run is cut short, and no two runs are joined.

Return the first and last id of every run, both included. Do not return `station`.

## Output

Two columns, `range_start` and `range_end`, with one row for each run. Rows come in ascending order of `range_start`. Each run has its own `range_start`, so there is only one possible order. If the table is empty, return no rows.
