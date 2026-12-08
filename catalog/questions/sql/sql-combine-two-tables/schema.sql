CREATE TABLE choir_singers (
  singer_id  INTEGER PRIMARY KEY,
  full_name  TEXT NOT NULL
);

CREATE TABLE singer_addresses (
  address_id INTEGER PRIMARY KEY,
  singer_id  INTEGER,            -- choir_singers.singer_id this address belongs to; NULL if linked to nobody
  town       TEXT NOT NULL,
  state_code TEXT NOT NULL
);
