CREATE TABLE ferry_seats (
  seat_no INTEGER PRIMARY KEY,   -- seat number along the row; numbers can skip
  is_free INTEGER NOT NULL       -- 1 if the seat is free, 0 if taken
);
