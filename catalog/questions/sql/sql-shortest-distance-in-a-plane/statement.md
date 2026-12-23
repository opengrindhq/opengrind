A survey team has pushed stakes into a field. Each row of `field_stakes` is one stake. `stake_id` is unique. `east_m` is how many metres the stake lies east of the origin, and `north_m` is how many metres it lies north of it. Both are whole numbers and are never NULL. A negative value means west or south. Two stakes can share an east value or a north value, but never both.

Return the shortest straight-line (Euclidean) distance, in metres, between any two different stakes. Round it to two decimal places. If the table has fewer than two stakes, return one row holding NULL.

## Output

One row with one column, `shortest_distance`.
