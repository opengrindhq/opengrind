A lab logs its readings under whole numbers. Each row of `logged_ids` is one reading. `log_id` is its number. It is unique, and it can be zero or negative. `station` is the station that wrote the reading, and this task does not use it. No column holds NULL.

A run is a block of ids that go up by one with none missing. Even one missing id splits two runs. An id with no neighbour on either side is a run of its own.

Return the first and last id of every run. Each run must be as long as it can be.

## Output

Two columns, `range_start` and `range_end`, with one row for each run. For a run of one id, both hold that id. Sort the rows by `range_start`, lowest first. If the table is empty, return no rows.
