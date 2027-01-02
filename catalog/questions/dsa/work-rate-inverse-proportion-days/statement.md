A job takes `workers_before` workers `days_before` days to finish. Every worker does the same amount of work each day.

Return how many days `workers_after` workers need to finish the same job. The workers always share the work evenly, so the job can end partway through a day.

<figure data-figure="question"></figure>

Return the answer as a decimal, not rounded to a whole number. An answer within `0.000001` of the true value is accepted.

## Constraints

- `1 <= workers_before <= 10^4`
- `1 <= days_before <= 10^4`
- `1 <= workers_after <= 10^4`
