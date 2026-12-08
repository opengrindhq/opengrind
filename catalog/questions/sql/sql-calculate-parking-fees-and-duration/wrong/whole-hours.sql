WITH mins AS (
  SELECT plate, lot, fee_paid,
         ROUND((julianday(left_at) - julianday(entered_at)) * 1440) AS minutes
  FROM parking_stays
),
per_lot AS (
  SELECT plate, lot, SUM(minutes) AS lot_minutes
  FROM mins
  GROUP BY plate, lot
),
totals AS (
  SELECT plate, SUM(fee_paid) AS total_fee,
         SUM(CAST(minutes AS INTEGER) / 60) AS whole_hours
  FROM mins
  GROUP BY plate
)
SELECT t.plate AS plate,
       ROUND(t.total_fee, 2) AS total_fee,
       ROUND(t.total_fee / t.whole_hours, 2) AS fee_per_hour,
       (SELECT p.lot FROM per_lot p
        WHERE p.plate = t.plate
        ORDER BY p.lot_minutes DESC, p.lot ASC
        LIMIT 1) AS busiest_lot
FROM totals t
ORDER BY t.plate;
