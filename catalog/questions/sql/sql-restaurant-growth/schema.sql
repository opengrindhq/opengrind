CREATE TABLE bistro_bills (
  bill_id     INTEGER PRIMARY KEY,
  served_on   TEXT NOT NULL,      -- day the bill was served, 'YYYY-MM-DD'; several bills can share a day
  amount_paid REAL NOT NULL       -- pounds the guest paid for this bill
);
