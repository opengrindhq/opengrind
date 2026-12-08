A toy shop sells stick kits. Each row of `stick_kits` is one kit, and its three columns hold the lengths in centimetres of the three sticks in that kit. `side_a`, `side_b` and `side_c` are whole numbers. None of them is ever NULL, and none is ever negative. A side can be zero.

Three lengths can form a triangle only when every length is greater than zero and each length is shorter than the other two added together. A length that is equal to the other two added together does not count as shorter. Lengths that are all equal do form a triangle.

For each kit, say whether its three sides can form a triangle. Use the text Yes when they can and No when they cannot.

## Output

Two columns: `kit_id` and `can_form_triangle`. `can_form_triangle` holds the text Yes or No. One row for each kit, in ascending order of `kit_id`. Each `kit_id` appears once.
