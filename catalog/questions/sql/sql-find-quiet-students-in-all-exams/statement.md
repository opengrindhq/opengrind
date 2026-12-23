A school ran several exams. Each row of `pupils` is one pupil. Each row of `sittings` is one pupil sitting one exam, with the `mark` that pupil got.

A pupil can sit many exams, each at most once, or none at all. An exam can have any number of sittings, even one. `mark` is never NULL. Two pupils can have the same name.

Return the `pupil_name` of every pupil who sat at least one exam and never had the highest or the lowest mark in any exam they sat.

If several pupils share an exam's highest mark, all of them have the highest mark. The same goes for the lowest. If an exam has only one sitting, that mark is both the highest and the lowest.

## Output

One column, `pupil_name`, with one row for each matching pupil. The rows can come in any order.
