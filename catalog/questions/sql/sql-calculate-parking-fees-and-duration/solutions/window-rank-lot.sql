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
ranked AS (
  SELECT plate, lot,
         ROW_NUMBER() OVER (PARTITION BY plate ORDER BY lot_minutes DESC, lot ASC) AS rn
  FROM per_lot
),
totals AS (
  SELECT plate, SUM(fee_paid) AS total_fee, SUM(minutes) AS total_minutes
  FROM mins
  GROUP BY plate
)
SELECT t.plate AS plate,
       ROUND(t.total_fee, 2) AS total_fee,
       ROUND(t.total_fee / (t.total_minutes / 60.0), 2) AS fee_per_hour,
       r.lot AS busiest_lot
FROM totals t
JOIN ranked r ON r.plate = t.plate AND r.rn = 1
ORDER BY t.plate;
