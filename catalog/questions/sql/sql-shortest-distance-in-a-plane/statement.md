A survey team has pushed stakes into a field to mark the corners of a planned plot. Each row of `field_stakes` is one stake. `stake_id` is unique. `east_m` is how many metres the stake lies east of the origin, and `north_m` is how many metres it lies north. A negative value means west or south. Both coordinates are integers and are never NULL. No two stakes share both `east_m` and `north_m`.

Find the shortest straight-line (Euclidean) distance between any two different stakes. For two stakes, take the difference in east values and the difference in north values, square each difference, add the two squares, and then find the length whose square is that sum. Compare every pair of different stakes exactly once; which stake of a pair you name first does not change the answer. A pair of stakes that shares an east value or a north value is still a pair to compare. Round the shortest distance to two decimal places, with halves rounded up. If the table has fewer than two stakes there is no pair, and the answer is one row holding NULL.

## Output

One column, `shortest_distance`, with one row: the smallest distance, rounded to two decimal places. The rows can come in any order.
