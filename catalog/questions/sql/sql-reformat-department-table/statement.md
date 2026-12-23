A garden centre records its takings by department and month. Each row of `garden_takings` holds the `revenue`, in pounds, of one `department` in one `month_no`, from 1 for January to 12 for December. A department has at most one row for each month, and `revenue` is never NULL. A month with no figure has no row.

Return one row for each department in the table, with its revenue for each month in a column of its own. Show each revenue as it is stored, without rounding. Where a department has no row for a month, show NULL. If the table is empty, return no rows.

## Output

Thirteen columns, in this order: `department`, `jan`, `feb`, `mar`, `apr`, `may`, `jun`, `jul`, `aug`, `sep`, `oct`, `nov`, `dec`. Sort the rows by `department`, ascending.
