A film studio books crew onto shoots. Each row of `shoots` is one shoot. `shoot_title` is its name, and no two shoots share a title. Each row of `crew` is one crew member. `years_experience` is a whole number of years and is never NULL. Each row of `staffing` says that one crew member works on one shoot. A crew member can work on several shoots, and a shoot can have one crew member or many. Every `shoot_id` and `crew_id` in `staffing` matches a row in its table. A shoot with no rows in `staffing` has no crew.

For each shoot that has at least one crew member, return the shoot's title and the average `years_experience` of the crew on that shoot, rounded to two decimal places. A half rounds away from zero. A crew member who works on two shoots counts in the average of each of them. Shoots with no crew are not returned.

## Output

Two columns: `shoot_title` and `avg_years_experience`. One row for each shoot that has crew. The rows can come in any order.
