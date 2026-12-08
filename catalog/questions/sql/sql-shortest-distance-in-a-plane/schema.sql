CREATE TABLE field_stakes (
  stake_id INTEGER PRIMARY KEY,
  east_m   INTEGER NOT NULL,   -- metres east of the origin; may be negative
  north_m  INTEGER NOT NULL    -- metres north of the origin; may be negative
);
