A clinic keeps one row per member of staff in `clinic_staff`. `staff_id` is the member's id and `full_name` is their name. `reports_to` holds the `staff_id` of the person that member reports to. It is NULL when no manager is on record for that member.

Staff member 1 is the head of the clinic. Their `reports_to` is 1, so they are recorded as reporting to themself.

Return the id and name of every member of staff who reports to staff member 1, either directly or through one or more other managers in between. Staff member 1 is not returned. A member whose chain of managers does not lead to staff member 1 is not returned.

## Output

Two columns, `id` (the member's `staff_id`) and `name` (their `full_name`). Rows come in ascending order of `id`.
