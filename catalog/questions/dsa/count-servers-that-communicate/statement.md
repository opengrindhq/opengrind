A data centre is laid out as a grid with some rows and some columns. A cell holding `1` has a server on it. A cell holding `0` is empty.

Two servers can talk to each other when they sit in one line, either across a row or down a column. Distance does not matter, and the servers in between do not block the line.

Count the servers that share a row or a column with at least one other server.

## Constraints

- The grid has between 1 and 250 rows, and between 1 and 250 columns.
- Every row has the same number of columns.
- Every cell holds 0 or 1.
