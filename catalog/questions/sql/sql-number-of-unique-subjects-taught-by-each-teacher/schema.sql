CREATE TABLE class_listings (
  listing_id  INTEGER PRIMARY KEY,
  tutor       TEXT NOT NULL,   -- name of the teacher who runs the listing
  subject     TEXT,            -- subject taught; NULL when no subject has been set yet
  dept        TEXT NOT NULL    -- department that runs the listing; the same subject can appear in several
);
