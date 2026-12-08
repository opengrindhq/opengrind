CREATE TABLE shoppers (
  shopper_id  INTEGER PRIMARY KEY,
  nickname    TEXT NOT NULL,
  referred_by INTEGER              -- shopper_id of whoever referred them; NULL if nobody did
);
