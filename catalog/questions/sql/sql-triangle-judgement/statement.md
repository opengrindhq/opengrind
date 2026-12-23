A toy shop sells kits of three sticks. The table `stick_kits` has one row for each kit. `side_a`, `side_b` and `side_c` are the lengths of its sticks in whole centimetres. A length is never NULL or negative, but it can be 0.

Three sticks can form a triangle when both of these are true:

- every length is greater than 0;
- each length is less than the other two added together. A length equal to the other two added together does not pass.

For each kit, say `Yes` if its sticks can form a triangle and `No` if they can't. If the table is empty, return no rows.

## Output

Two columns: `kit_id` and `can_form_triangle`, which holds `Yes` or `No`. Return one row for every kit, sorted by `kit_id`, smallest first. No two kits share a `kit_id`.
