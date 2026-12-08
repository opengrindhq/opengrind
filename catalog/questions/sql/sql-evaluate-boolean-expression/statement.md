A bike-share keeps a bike count for each station. Each row of `stations` is one station. `station_name` is its name and is unique in the table. `bikes` is how many bikes the station holds right now. `bikes` is never NULL. It can be zero, or negative when the station owes bikes to the network.

The table `checks` holds comparisons to test. Each row is one check, with `check_id`, `left_station`, `op` and `right_station`. `check_id` is unique and never NULL. `op` is one of the three texts '>', '<' or '='. Neither column is ever NULL. Both station names in a check always match a row of `stations`. A check may name the same station on both sides.

For each check, decide whether the bike count of the left station stands in the relation `op` to the bike count of the right station. For '>' the left count must be bigger. For '<' the left count must be smaller. For '=' the two counts must be equal. When the two counts are equal, '>' and '<' do not hold, and '=' holds.

Return the check's id, its two station names and its operator, and a column `holds`. `holds` is the text 'true' when the check holds and the text 'false' when it does not. Use exactly these two text values. If `checks` is empty, return no rows.

## Output

Five columns: `check_id`, `left_station`, `op`, `right_station`, `holds`. One row for each check, in ascending order of `check_id`. `check_id` is unique, so the order is fixed.
