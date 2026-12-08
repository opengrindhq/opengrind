A music school holds termly exams. Each row of `pupil_marks` says how one pupil did in one class. `pupil_id` is the pupil, `class_id` is the class, and `mark` is the mark the pupil got in that class. Each pupil has at most one row for each class.

A `mark` can be NULL. A NULL mark means the class has not been marked yet for that pupil. It is not a mark at all, so it must never count as the best mark.

For each pupil who has at least one real mark, return the class in which that pupil got their highest mark, together with that mark. If the highest mark is shared by several classes, return only the class with the smallest `class_id`. A pupil whose marks are all NULL is left out, and so is a pupil with no rows at all.

## Output

Three columns: `pupil_id`, `class_id`, `mark`. One row for each pupil who is returned, ordered by `pupil_id` ascending. Each pupil appears once in the result.
