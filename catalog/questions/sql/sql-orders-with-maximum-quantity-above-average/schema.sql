CREATE TABLE print_lines (
  job_id   INTEGER NOT NULL,   -- the print job this line belongs to
  line_no  INTEGER NOT NULL,   -- numbers the lines of one job: 1, 2, ...
  copies   INTEGER NOT NULL,   -- copies asked for on this line
  PRIMARY KEY (job_id, line_no)
);
