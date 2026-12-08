CREATE TABLE stick_kits (
  kit_id  INTEGER PRIMARY KEY,
  side_a  INTEGER NOT NULL,   -- length of the first stick, in cm; never NULL, never negative, may be 0
  side_b  INTEGER NOT NULL,   -- length of the second stick, in cm
  side_c  INTEGER NOT NULL    -- length of the third stick, in cm
);
