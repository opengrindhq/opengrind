CREATE TABLE ferry_bookings (
  booking_id   INTEGER PRIMARY KEY,
  passenger_id INTEGER NOT NULL,
  booked_on    TEXT NOT NULL,   -- day the booking was made, 'YYYY-MM-DD'; several bookings can share a day
  fare         REAL NOT NULL    -- pounds paid for this booking
);
