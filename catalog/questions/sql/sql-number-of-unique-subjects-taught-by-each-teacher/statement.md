A school keeps its class listings in `class_listings`, one row for each listing. `tutor` is the teacher who runs it, `subject` is the subject taught, and `dept` is the department that runs it. `subject` is NULL when no subject has been set yet. The other columns are never NULL, and the table can be empty.

For each tutor, count the different subjects they teach.

- A subject counts once for a tutor, however many listings or departments it appears in.
- A NULL is not a subject, so it adds nothing to the count.
- A tutor whose listings all have a NULL subject still appears, with a count of 0.

## Output

Two columns: `tutor` and `subject_count`. One row for each tutor with at least one listing, in ascending order of `tutor`.
