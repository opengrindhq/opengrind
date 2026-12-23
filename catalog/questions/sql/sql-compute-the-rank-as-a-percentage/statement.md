A choir auditions singers for its voice parts. Each row of `choir_auditions` is one audition: `audition_id` identifies it, `voice_part` is the part, `singer` is the singer's name and `score` is a whole number. No column is ever NULL. Names and scores can repeat.

For each audition, find the singer's percentile inside their own `voice_part`. It is the number of other singers in the part who scored strictly lower, divided by the number of other singers in the part. An equal score is not lower.

A singer alone in a part has nobody to compare with, so that percentile is 0.00.

## Output

Three columns: `audition_id`, `voice_part` and `percentile`, rounded to two decimals. Give one row for each audition, in ascending order of `voice_part`, then of `audition_id`. An empty table gives no rows.
