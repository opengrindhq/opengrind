CREATE TABLE hall_bookings (
  booking_id INTEGER PRIMARY KEY,
  hall_code  TEXT NOT NULL,      -- which hall, such as 'North'
  starts_at  TEXT NOT NULL,      -- 'YYYY-MM-DD HH:MM:SS'
  ends_at    TEXT NOT NULL       -- always later than starts_at
);
