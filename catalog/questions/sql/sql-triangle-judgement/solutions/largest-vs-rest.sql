SELECT kit_id,
       CASE WHEN MIN(side_a, side_b, side_c) > 0
             AND 2 * MAX(side_a, side_b, side_c) < side_a + side_b + side_c
            THEN 'Yes' ELSE 'No' END AS can_form_triangle
FROM stick_kits
ORDER BY kit_id;
