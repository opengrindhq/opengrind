SELECT kit_id,
       CASE WHEN side_a <> side_b AND side_b <> side_c AND side_a <> side_c
             AND side_a > 0 AND side_b > 0 AND side_c > 0
             AND side_a < side_b + side_c
             AND side_b < side_a + side_c
             AND side_c < side_a + side_b
            THEN 'Yes' ELSE 'No' END AS can_form_triangle
FROM stick_kits
ORDER BY kit_id;
