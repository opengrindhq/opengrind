CREATE TABLE enrollees (
  enrollee_id    INTEGER PRIMARY KEY,
  first_name     TEXT NOT NULL,
  diagnosis_codes TEXT             -- codes separated by single spaces; NULL if the form was left blank
);
