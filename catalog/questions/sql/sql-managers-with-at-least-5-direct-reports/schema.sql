CREATE TABLE bakers (
  baker_id   INTEGER PRIMARY KEY,
  baker_name TEXT NOT NULL,
  reports_to INTEGER   -- baker_id of this baker's lead; NULL for a baker with no lead
);
