A school ran several exams this year. Each row of `pupils` is one pupil. Each row of `sittings` is one pupil sitting one exam: `exam_code` names the exam, `pupil_id` says who sat it, and `mark` is the mark that pupil got. A pupil can sit many exams, but sits each exam at most once. Many or few pupils can sit an exam. `mark` is never NULL. Two pupils can get the same mark in one exam. A pupil who sat no exam has no rows in `sittings`.

In each exam, the highest mark is the largest mark any pupil got in it, and the lowest mark is the smallest. If two or more pupils share the highest mark, every one of them counts as holding the highest mark. The same holds for the lowest mark. If an exam has only one sitting, that pupil holds both the highest and the lowest mark. If every pupil in an exam got the same mark, every one of them holds both.

Return the `pupil_name` of every pupil who sat at least one exam and who, in every exam they sat, held neither the highest mark nor the lowest mark of that exam. A pupil who sat no exam is not returned.

## Output

One column, `pupil_name`, with one row for each matching pupil. The rows can come in any order.
