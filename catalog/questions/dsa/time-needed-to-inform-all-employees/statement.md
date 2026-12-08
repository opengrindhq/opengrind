A company has `n` employees, labelled 0 through n - 1. Employee `head_id` runs the company at the top.

Every other employee reports to exactly one manager. `manager[i]` is the manager of employee `i`, and `manager[head_id]` is -1. The reporting lines form a tree, so every employee can follow their managers up to the head.

News starts with the head. An employee who has the news needs `inform_time[i]` minutes to pass it on to all of their direct reports. Once that time is up, every direct report has the news and starts passing it on to their own reports in the same way. An employee with no reports passes nothing on.

Return the number of minutes until every employee has the news.

## Constraints

- `1 <= n <= 10^5`
- `0 <= head_id < n`
- `manager.length == n`
- `manager[head_id] == -1`, and for every other employee `0 <= manager[i] < n`
- `inform_time.length == n`
- `0 <= inform_time[i] <= 1000`
- `inform_time[i] == 0` for any employee with no direct reports
- Every employee can reach the head by following managers up the tree.
