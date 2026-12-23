A tutoring centre runs mock exams. Each row of `mock_results` is one exam sat by one pupil in one subject, and `result_id` identifies the row. `pupil` is the pupil's name, and each name is one pupil. `sat_on` is the day of the exam, as text such as '2026-03-07'. `score` is the mark. No column is ever NULL.

A pupil can sit several subjects, and several exams in the same subject, but at most one exam in a subject on any day.

Find each pupil and subject where the pupil improved. That means the pair has at least two exams, and the score on the latest `sat_on` is strictly higher than the score on the earliest `sat_on`. Scores in between do not matter.

## Output

Two columns: `pupil` and `subject`. One row for each pair that improved, ordered by `pupil` from A to Z, then by `subject` from A to Z.
