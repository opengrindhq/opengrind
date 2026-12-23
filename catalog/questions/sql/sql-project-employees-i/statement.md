A film studio books crew onto shoots. Each row of `shoots` is one shoot, and no two shoots share a `shoot_title`. Each row of `crew` is one person, and `years_experience` is a whole number of years. Each row of `staffing` puts one person on one shoot, and no such pair appears twice. No column is ever NULL.

A person can be on several shoots or on none. A shoot can have several people, one, or none.

For each shoot that has crew, return its title and the average `years_experience` of the people on it:

- A person on two shoots counts in the average of both.
- Round the average to two decimal places. A half rounds away from zero.
- Leave out a shoot with no crew.

## Output

Two columns, in this order: `shoot_title` and `avg_years_experience`. One row for each shoot that has crew, in any order.
