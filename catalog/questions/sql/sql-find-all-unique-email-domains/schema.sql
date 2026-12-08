CREATE TABLE choir_members (
  member_id     INTEGER PRIMARY KEY,
  full_name     TEXT NOT NULL,
  contact_email TEXT             -- the member's email address, or NULL if none is on file
);
