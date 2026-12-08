A school runs cooking courses. Each row of `pupils` is one pupil. `group_id` is the number of the course group the pupil is placed in. A NULL `group_id` means the pupil has not been placed in any group yet.

Each row of `course_groups` is one course group. `group_id` is its number, and it can be NULL for a draft group that has not been numbered yet. A draft group has no number, so no pupil can be placed in it. Two pupils can have the same `full_name`.

A pupil's `group_id` may hold a number that has no row in `course_groups`. Such a pupil is in a group that has been removed.

Return the `pupil_id` and `full_name` of every pupil whose `group_id` is filled in but matches no group in `course_groups`. Pupils with no `group_id` are not returned. Pupils whose group does exist are not returned.

## Output

Two columns, `pupil_id` and `full_name`, with one row for each matching pupil. Each pupil appears once. The rows can come in any order.
