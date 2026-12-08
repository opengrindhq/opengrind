CREATE TABLE technicians (
  tech_id     INTEGER PRIMARY KEY,
  shop        TEXT NOT NULL,      -- the repair shop where the technician works
  monthly_pay INTEGER NOT NULL    -- pay for one month, in whole units
);
