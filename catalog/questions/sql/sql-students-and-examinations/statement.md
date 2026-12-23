A music school runs graded tests. Each row of `pupils` is one pupil. Two pupils can share a name, and `pupil_id` tells them apart. Each row of `instruments` is one instrument, and no two share a label.

Each row of `grade_sittings` is one sitting: one pupil took a test on one instrument, on the date in `sat_on`. A pupil may sit the same instrument many times, even on the same day. No column is ever NULL. Every sitting names a pupil and an instrument that have rows in their tables.

For every pupil and every instrument, count that pupil's sittings on that instrument. A pair with no sitting still gets a row, with a count of 0.

## Output

Three columns, in this order: `pupil_name`, `instrument_label`, `sittings`. One row for each pupil on each instrument, in any order.
