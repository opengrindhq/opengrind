CREATE TABLE studio_payments (
  payment_id  INTEGER PRIMARY KEY,
  member_code TEXT NOT NULL,   -- the member who made the payment
  paid_on     TEXT NOT NULL,   -- day of the payment, 'YYYY-MM-DD'; several payments can share a day
  amount      REAL NOT NULL    -- pounds paid in this payment
);
