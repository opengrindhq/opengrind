CREATE TABLE ferry_charges (
  charge_id    INTEGER PRIMARY KEY,
  charged_at   TEXT NOT NULL,     -- 'YYYY-MM-DD HH:MM:SS', the time of the attempt
  card_country TEXT,              -- country the card was issued in; NULL if unknown
  amount       REAL NOT NULL,     -- pounds charged for this attempt
  status       TEXT NOT NULL      -- 'approved' or 'declined'
);
