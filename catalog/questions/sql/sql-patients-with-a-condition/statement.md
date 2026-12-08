A community health program keeps one row per enrollee in `enrollees`. `diagnosis_codes` holds the codes that the intake nurse wrote for that enrollee. Codes are separated by single spaces, for example `HYP2 DIAB1`. The value is NULL when the intake form was left blank. It is an empty string when the form was filled in but no code was written.

A code is one word between two spaces, or between the start or end of the text and a space. Codes are compared exactly as written, so `diab1` is not the same code as `DIAB1`.

Return the id of every enrollee who has at least one code that starts with `DIAB1`. A code such as `DIAB10` starts with `DIAB1`, so it counts. A code that has other letters in front of `DIAB1`, such as `XDIAB1`, does not count. An enrollee with no codes is left out.

## Output

One column, `enrollee_id`. One row for each matching enrollee, with no repeats, ordered by `enrollee_id` from smallest to largest.
