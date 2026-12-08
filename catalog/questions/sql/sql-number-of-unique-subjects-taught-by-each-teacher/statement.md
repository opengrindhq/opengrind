A school timetable keeps one row for each class listing in `class_listings`. `tutor` is the name of the teacher who runs the listing. `subject` is the subject taught, or NULL when no subject has been set yet. `dept` is the department that runs the listing. The same subject can appear under more than one department, and a tutor can have many listings.

For each tutor, count the different subjects they teach. Two listings with the same subject count once, whether they are in the same department or in different ones. Listings with a NULL subject are not a subject, so they do not add to the count. A tutor whose listings all have a NULL subject still appears in the result, with a count of 0.

## Output

Two columns, `tutor` and `subject_count`, with one row for each tutor who has at least one listing. Order the rows by `tutor` in ascending order. Each tutor appears once.
