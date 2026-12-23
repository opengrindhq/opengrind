SELECT a.day_no, a.on_date, a.visitors
FROM reading_room_log AS a
JOIN reading_room_log AS b ON b.day_no = a.day_no + 1
JOIN reading_room_log AS c ON c.day_no = a.day_no + 2
WHERE a.visitors >= 100
  AND b.visitors >= 100
  AND c.visitors >= 100
ORDER BY a.day_no;
