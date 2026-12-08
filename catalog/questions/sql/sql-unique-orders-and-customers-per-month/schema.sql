CREATE TABLE studio_bookings (
  booking_id  INTEGER PRIMARY KEY,
  member_ref  INTEGER NOT NULL,   -- member who made the booking
  booked_on   TEXT NOT NULL,      -- day the booking was made, 'YYYY-MM-DD'
  fee_paid    REAL NOT NULL       -- pounds paid for this booking
);
