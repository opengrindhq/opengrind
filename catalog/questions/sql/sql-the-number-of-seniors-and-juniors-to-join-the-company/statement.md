A company has 100000 pounds to spend on new hires. Each row of `applicants` is one candidate. `applicant_id` is unique, and `grade` is 'senior' or 'junior'. `salary` is what the candidate would cost, a whole number of pounds above 0. Two candidates can have the same salary. No column can hold NULL.

Seniors are hired first. Take them from the lowest salary to the highest, and on equal salaries take the lower `applicant_id` first. Hire each one while the total salary of the hired seniors, this one included, is at most 100000. Stop at the first senior who would take the total above 100000.

Juniors are hired next, in the same order and by the same rule. Their limit is the money the hired seniors left: 100000 minus the total salary of those seniors.

Return how many seniors and how many juniors are hired. A grade with no hires shows 0, even when the table has no candidates of that grade or no rows at all.

## Output

Two columns: `grade` and `hired`, the number of candidates hired. Always two rows, one for 'senior' and one for 'junior', in any order.
