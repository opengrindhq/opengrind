A choir holds auditions and sorts its singers into voice parts. Each row of `choir_auditions` is one audition. `audition_id` identifies the audition, `voice_part` is the part the singer auditioned for, `singer` is the singer's name, and `score` is the whole-number score from the audition. No column is ever NULL. Two singers can share a name, and two singers can share a score.

For each audition, compare the singer only with the other singers in the same `voice_part`. The percentile is the number of those other singers who scored strictly lower, divided by the number of other singers in the part, rounded to two decimals. A singer with the same score as yours does not count as lower. Singers in different voice parts are never compared.

A voice part with only one singer has no other singer to compare with, so that singer's percentile is 0.00. If the table is empty, the answer has no rows.

## Output

Three columns: `audition_id`, `voice_part`, `percentile`. One row for each audition, in ascending order of `voice_part`, then in ascending order of `audition_id`. Give `percentile` rounded to two decimals.
