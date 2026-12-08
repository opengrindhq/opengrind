SELECT kit_id,
       CASE WHEN side_a + side_b > side_c
              OR side_a + side_c > side_b
              OR side_b + side_c > side_a
            THEN 'Yes' ELSE 'No' END AS can_form_triangle
FROM stick_kits
ORDER BY kit_id;
