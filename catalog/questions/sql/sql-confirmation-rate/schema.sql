CREATE TABLE musicians (
  musician_id INTEGER PRIMARY KEY,
  stage_name  TEXT NOT NULL
);

CREATE TABLE hold_requests (
  request_id  INTEGER PRIMARY KEY,
  musician_id INTEGER NOT NULL,  -- the musician the request was sent to
  outcome     TEXT NOT NULL      -- 'confirmed', 'declined' or 'timed_out'; never NULL
);
