SELECT DISTINCT a.passengers
FROM ferry_headcounts a
JOIN ferry_headcounts b ON b.head_id = a.head_id + 1 AND b.passengers = a.passengers
JOIN ferry_headcounts c ON c.head_id = a.head_id + 2 AND c.passengers = a.passengers;
