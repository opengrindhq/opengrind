A council sends three groups of delegates to a meeting. Each group is one table: `north_delegates`, `south_delegates` and `reserve_delegates`. Each row is one entry, and `delegate_name` is never NULL. The same name can appear more than once in a table, and each repeated entry counts as its own row.

Pick exactly one entry from each table. The three picked names must be pairwise different: the north name differs from the south name, the north name differs from the reserve name, and the south name differs from the reserve name. Names are compared exactly as stored. 'Ada' and 'ada' are different names, and so are 'Ada' and 'Ada ' with a trailing space. The `entry_id` column is only a row number and plays no part in the answer.

Return every valid choice of three entries, with the three names side by side. If any of the three tables is empty, nothing is returned.

## Output

Three columns: `north_name`, `south_name` and `reserve_name`, holding the name picked from each table. One row for each valid choice. Order the rows by `north_name`, then `south_name`, then `reserve_name`, all ascending, in plain text order where capital letters sort before lowercase ones. Two rows with the same three names are identical, so their order among themselves does not matter.
