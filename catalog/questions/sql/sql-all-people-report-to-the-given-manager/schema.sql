CREATE TABLE clinic_staff (
  staff_id   INTEGER PRIMARY KEY,
  full_name  TEXT NOT NULL,
  reports_to INTEGER              -- staff_id of the person this member reports to; NULL if no manager is on record; staff 1 reports to themself
);
