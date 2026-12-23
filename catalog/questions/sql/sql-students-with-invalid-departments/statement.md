A school runs cooking courses. Each row of `pupils` is one pupil, and `group_id` is the number of the pupil's course group. It is NULL when the pupil has no group yet.

Each row of `course_groups` is one group, and `group_id` is its number. It is NULL for a draft group that has no number yet.

Some groups have been removed, so a pupil's `group_id` may hold a number that no row of `course_groups` has.

Return every pupil whose `group_id` is filled in but matches no `group_id` in `course_groups`. Leave out pupils whose `group_id` is NULL.

## Output

Two columns, `pupil_id` and `full_name`, with one row for each such pupil. Two pupils can have the same `full_name`; each one that qualifies gets a row. The rows can come in any order.
