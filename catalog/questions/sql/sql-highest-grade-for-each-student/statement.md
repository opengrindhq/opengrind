Each row of `pupil_marks` is one pupil in one class. `pupil_id` is the pupil, `class_id` is the class, and `mark` is the pupil's mark there. A pupil has at most one row for each class. `mark` is NULL when the class is not marked yet; no other column is ever NULL.

For each pupil, return the class where they got their highest mark, with that mark:

- If several classes share the highest mark, return only the one with the smallest `class_id`.
- A NULL is not a mark. A pupil whose marks are all NULL is left out.

## Output

Three columns: `pupil_id`, `class_id` and `mark`, with one row for each pupil returned. Order the rows by `pupil_id`, lowest first. If the table is empty, return no rows.
