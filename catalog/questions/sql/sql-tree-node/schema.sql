CREATE TABLE sections (
  section_id   INTEGER PRIMARY KEY,
  section_name TEXT NOT NULL,
  sits_under   INTEGER            -- section_id of the section this one sits directly inside; NULL if nothing is above it
);
