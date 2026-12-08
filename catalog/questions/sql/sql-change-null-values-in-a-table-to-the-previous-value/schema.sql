CREATE TABLE lamp_checks (
  check_no  INTEGER PRIMARY KEY,  -- order of the check in the log; unique
  oil_level REAL                  -- litres read from the gauge; NULL if the gauge was not read
);
