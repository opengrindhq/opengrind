CREATE TABLE choir_seats (
  row_key  INTEGER PRIMARY KEY,  -- order the row was typed in; says nothing about seating
  seat_no  INTEGER NOT NULL,     -- seat number, 1 upwards with no gaps; each seat appears once
  singer   TEXT NOT NULL         -- name of the singer in that seat
);
