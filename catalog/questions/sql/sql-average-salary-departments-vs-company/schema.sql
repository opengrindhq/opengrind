CREATE TABLE ferry_pay_slips (
  slip_id     INTEGER PRIMARY KEY,
  crew_group  TEXT NOT NULL,     -- crew the slip belongs to, e.g. 'deck'
  pay_month   TEXT NOT NULL,     -- 'YYYY-MM'
  monthly_pay INTEGER NOT NULL   -- whole pounds paid on this slip
);
