SELECT t.shop, t.tech_id, t.monthly_pay
FROM technicians AS t
WHERE 1 + (
        SELECT COUNT(*)
        FROM technicians AS u
        WHERE u.shop = t.shop
          AND (u.monthly_pay < t.monthly_pay
               OR (u.monthly_pay = t.monthly_pay AND u.tech_id < t.tech_id))
      ) IN (
        (SELECT (COUNT(*) + 1) / 2 FROM technicians AS v WHERE v.shop = t.shop),
        (SELECT (COUNT(*) + 2) / 2 FROM technicians AS v WHERE v.shop = t.shop)
      )
ORDER BY t.shop, t.monthly_pay, t.tech_id;
