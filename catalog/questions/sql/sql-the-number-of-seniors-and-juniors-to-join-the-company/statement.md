A company is filling a fixed budget of 100000 pounds for new hires. Each row of `applicants` is one candidate. `grade` is either 'senior' or 'junior'. `salary` is the whole number of pounds the candidate would cost, and it is never NULL. `applicant_id` is unique. Two candidates can have the same salary.

Hiring works in two rounds.

Round one: seniors. Sort the senior candidates from the cheapest salary to the most expensive. Ties in salary are broken by the lower `applicant_id` first. Go down that list and hire each candidate while the total salary of the seniors hired so far, including this candidate, is at most 100000. Stop at the first candidate whose hire would take the total above 100000. Do not skip over that candidate to hire a cheaper one further down the list. A total exactly equal to 100000 is within budget.

Round two: juniors. The money left is 100000 minus the total salary of the seniors hired in round one. Use the same rule on the junior candidates, sorted the same way, with that money left in place of 100000. Stop at the first junior whose hire would take the junior total above the money left.

Return how many seniors and how many juniors were hired. Both grades always appear, even when a grade has no hires. If the table is empty, both counts are 0.

## Output

Two columns: `grade` and `hired`. Exactly two rows: one with `grade` 'senior' and its count in `hired`, and one with `grade` 'junior' and its count in `hired`. The rows can come in any order.
