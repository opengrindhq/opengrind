SELECT r.day_no, r.on_date, r.visitors
FROM reading_room_log AS r
WHERE EXISTS (
  SELECT 1
  FROM reading_room_log AS a
  JOIN reading_room_log AS b ON b.day_no = a.day_no + 1
  JOIN reading_room_log AS c ON c.day_no = a.day_no + 2
  WHERE a.day_no BETWEEN r.day_no - 2 AND r.day_no
    AND a.visitors >= 100
    AND b.visitors >= 100
    AND c.visitors >= 100
)
ORDER BY r.day_no;
