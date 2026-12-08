WITH mins AS (
  SELECT plate, lot, entered_at, fee_paid,
         ROUND((julianday(left_at) - julianday(entered_at)) * 1440) AS minutes
  FROM parking_stays
),
totals AS (
  SELECT plate, SUM(fee_paid) AS total_fee, SUM(minutes) AS total_minutes
  FROM mins
  GROUP BY plate
)
SELECT t.plate AS plate,
       ROUND(t.total_fee, 2) AS total_fee,
       ROUND(t.total_fee / (t.total_minutes / 60.0), 2) AS fee_per_hour,
       (SELECT m.lot FROM mins m
        WHERE m.plate = t.plate
        ORDER BY m.entered_at DESC
        LIMIT 1) AS busiest_lot
FROM totals t
ORDER BY t.plate;
