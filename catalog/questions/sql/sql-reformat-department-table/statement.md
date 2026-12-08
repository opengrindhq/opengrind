A garden centre keeps one row for each department and month that has a figure. Each row of `garden_takings` gives the takings of one `department` in one `month_no`, where 1 is January and 12 is December. `revenue` is the takings in pounds and is never NULL. A department has at most one row for each month. A department with no row for a month had no figure for that month. A department can have a single row, or rows for all twelve months.

Return one row for each department that appears in `garden_takings`, with its revenue for each month of the year: `jan` for month 1, `feb` for month 2, and so on through `dec` for month 12. Show each revenue as it is stored, with no rounding. Where a department has no figure for a month, that cell is NULL. A department that is not in the table is not returned. If the table is empty, return no rows.

## Output

Thirteen columns, in this order: `department`, `jan`, `feb`, `mar`, `apr`, `may`, `jun`, `jul`, `aug`, `sep`, `oct`, `nov`, `dec`. One row for each department, in ascending order of `department`. Each department appears once.
