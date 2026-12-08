A payroll run pays a list of employees. Entry `hours[i]` is the number of hours worked by employee `i` in the period.

Each employee is paid `hourly_rate` for every hour up to 40. Each hour over 40 for that employee is paid at 1.5 times `hourly_rate`. Overtime is worked out for each employee on their own hours, not on the total of all hours.

Return `true` if the total pay for all employees is strictly less than `budget`. Return `false` if the total is equal to `budget` or more than it.

## Constraints

- `1 <= hours.length <= 100000`
- `0 <= hours[i] <= 168`
- `1 <= hourly_rate <= 1000`
- `0 <= budget <= 10^12`
