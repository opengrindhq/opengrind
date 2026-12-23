A bike-share wants to test claims about its stations, such as "Alder has more bikes than Birch".

Each row of `stations` is one station. `station_name` is unique. `bikes` is its bike count. The count can be zero, or negative when the station owes bikes.

Each row of `checks` is one claim to test. `check_id` is unique. `op` is one of the texts `'>'`, `'<'` or `'='`. `left_station` and `right_station` always name rows of `stations`, and they can name the same station.

No column in either table is ever NULL.

For each check, compare the left station's count with the right station's count:

- `'>'` holds when the left count is more than the right count.
- `'<'` holds when the left count is less than the right count.
- `'='` holds when the two counts are equal.

Return every check with a column `holds`: the text `'true'` when the check holds, and the text `'false'` when it doesn't. If `checks` is empty, return no rows.

## Output

Five columns: `check_id`, `left_station`, `op`, `right_station`, `holds`. One row for each check, in ascending order of `check_id`.
