CREATE TABLE intercom_calls (
  call_id    INTEGER PRIMARY KEY,
  dialled_by TEXT NOT NULL,     -- staff member who dialled
  reached    TEXT NOT NULL,     -- staff member who was called; never equal to dialled_by
  seconds    INTEGER NOT NULL   -- length of the call in whole seconds
);
