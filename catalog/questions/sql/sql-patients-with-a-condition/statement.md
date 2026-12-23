The table `enrollees` has one row for each person in a health program. `enrollee_id` is different on every row.

`diagnosis_codes` holds all of a person's codes in one text, with a single space between codes, as in `HYP2 DIAB1`. It is `NULL` when the form was left blank, and an empty text when no code was written. The same code can appear twice.

Return the id of every enrollee who has at least one code that starts with `DIAB1`.

- The code can be anywhere in the list.
- `DIAB10` starts with `DIAB1`, so it counts. `XDIAB1` does not.
- Capitals matter: `diab1` does not count.

## Output

One column, `enrollee_id`, with one row for each enrollee who matches. Sort by `enrollee_id`, smallest first.
