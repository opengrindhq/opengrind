A music school runs graded tests. Each row of `pupils` is one pupil. Each row of `instruments` is one instrument. Each row of `grade_sittings` is one graded test that one pupil sat on one instrument, on the date in `sat_on`. A pupil may sit the same instrument many times, even on the same day, and each sitting is its own row. No column is ever NULL. Every sitting names a pupil and an instrument that have rows in their tables. Some pupils have never sat a test, and some instruments have never been tested.

For every pupil and every instrument, count the sittings that pupil made on that instrument. Keep every pupil and every instrument in the result, so a pair with no sitting gets a count of 0.

## Output

Three columns: `pupil_name`, `instrument_label`, `sittings`. One row for each pupil and each instrument, so every pair appears once. The rows can come in any order.
