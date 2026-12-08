CREATE TABLE crew_rota (
  crew_id     INTEGER PRIMARY KEY,
  member_name TEXT NOT NULL,
  shift_slot  TEXT              -- usually 'early' or 'late'; NULL when no shift is set yet
);
