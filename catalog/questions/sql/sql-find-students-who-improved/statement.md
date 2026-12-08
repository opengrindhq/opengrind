A tutoring centre runs mock exams. Each row of `mock_results` is one mock exam sat by one pupil in one subject. `pupil` is the pupil's name, and each name identifies one pupil. `subject` is the subject sat. `sat_on` is the day of the exam, as text such as '2026-03-07'. `score` is the mark the pupil got. Neither `sat_on` nor `score` is ever NULL. A pupil sits at most one exam in a subject on a given day. A pupil can sit several subjects, and several exams in the same subject over time.

For each pupil and subject that has at least two exams, compare the score on the latest exam with the score on the earliest exam, going by `sat_on`. Keep the pair only if the latest score is strictly higher than the earliest. Exams between the first and the last do not affect the answer. A pair with only one exam is never kept. Scores are compared exactly as stored.

## Output

Two columns: `pupil` and `subject`. One row for each kept pair, ordered by `pupil` ascending, then by `subject` ascending. Each pair appears once, so this order is the only one possible.
